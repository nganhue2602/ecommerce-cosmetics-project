using Washup.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using Washup.Web.Data;
using Washup.Web.Services;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
public class CheckoutController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly VoucherService _vouchers;
    private readonly MultiShopCheckoutService _multiShop;
    private readonly ShippingService _shipping = new();

    public CheckoutController(
        ApplicationDbContext db,
        VoucherService vouchers, MultiShopCheckoutService multiShop)
    {
        _db = db;
        _vouchers = vouchers;
        _multiShop = multiShop;
    }

    private async Task<CartViewModel?> GetCartAsync(string? selectedIds = null)
    {
        var json = HttpContext.Session.GetString("WashupCart");

        var cart = string.IsNullOrEmpty(json)
            ? new List<CartSessionItem>()
            : JsonSerializer.Deserialize<List<CartSessionItem>>(json)
                ?? new List<CartSessionItem>();

        if (selectedIds == null)
        {
            cart = cart.Where(x => x.Selected).ToList();
        }
        else
        {
            var idsToBuy = new HashSet<int>();

            foreach (var value in selectedIds.Split(','))
            {
                if (!int.TryParse(value, out var id) || id <= 0)
                    return null;

                idsToBuy.Add(id);
            }

            if (idsToBuy.Any(id =>
                !cart.Any(x => x.ServiceId == id)))
                return null;

            cart = cart.Where(x =>
                idsToBuy.Contains(x.ServiceId)).ToList();
        }

        var ids = cart.Select(x => x.ServiceId).ToList();

        var services = await _db.Services
            .AsNoTracking()
            .Include(x => x.Shop)
            .Where(x => ids.Contains(x.ServiceId)
                && x.IsActive && x.Shop.IsActive)
            .ToListAsync();

        var model = new CartViewModel();

        foreach (var item in cart)
        {
            var service = services.FirstOrDefault(
                x => x.ServiceId == item.ServiceId);

            if (service == null ||
                item.Quantity < 0.01m ||
                item.Quantity > 100m)
            {
                return null;
            }

            model.Items.Add(new CartItemViewModel
            {
                ServiceId = service.ServiceId,
                ShopId = service.ShopId,
                ServiceName = service.ServiceName,
                ShopName = service.Shop.ShopName,
                UnitPrice = service.Price,
                Quantity = item.Quantity
            });
        }

        return model;
    }

    private async Task PrepareView()
    {
        if (int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var addressUserId))
        {
            ViewBag.SavedAddresses = await _db.CustomerAddresses
                .AsNoTracking()
                .Where(x => x.UserId == addressUserId)
                .OrderBy(x => x.Label)
                .ToListAsync();
        }

        ViewBag.PickupTimeSlots = new[]
        {
            "08:00 - 10:00",
            "10:00 - 12:00",
            "13:00 - 15:00",
            "15:00 - 17:00",
            "17:00 - 19:00",
            "19:00 - 21:00"
        };
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? code)
    {
        var cart = await GetCartAsync();

        if (cart == null || !cart.Items.Any())
        {
            return Redirect("/cart.html");
        }



        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.UserId == userId && x.IsActive);

        if (user == null)
            return Forbid();

        var shops = await _multiShop.QuoteAsync(cart, code);

        var model = new CheckoutViewModel
        {
            CheckoutToken = Guid.NewGuid().ToString("N"),
            SelectedIds = string.Join(",", cart.Items.Select(x => x.ServiceId)),
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber ?? "",
            Address = user.DefaultAddress ?? "",
            Cart = cart,
            Shops = shops,
            VoucherCode = shops.Any(x => x.VoucherApplied)
                ? code : null,
            ShippingFee = shops.Sum(x => x.ShippingFee),
            Discount = shops.Sum(x => x.Discount),
            TotalAmount = shops.Sum(x => x.TotalAmount)
        };

        ViewBag.VoucherError = string.Join(" | ",
            shops.Where(x => !string.IsNullOrEmpty(x.VoucherMessage))
                .Select(x => x.ShopName + ": " + x.VoucherMessage));

await PrepareView();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(
        [Bind("FullName,PhoneNumber,Address,Note,PickupDate,PickupTimeSlot,VoucherCode,PaymentMethod,CheckoutToken,SelectedIds")]
        CheckoutViewModel model)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        if (!await _db.Users.AnyAsync(x =>
            x.UserId == userId && x.IsActive))
        {
            return Forbid();
        }
        if (!Guid.TryParseExact(model.CheckoutToken, "N", out var checkoutId))
        {
            return BadRequest("Checkout Token không hợp lệ.");
        }

        model.CheckoutToken = checkoutId.ToString("N");

        var existingIds = await _db.Orders
            .AsNoTracking()
            .Where(x => x.UserId == userId
                && x.CheckoutToken == model.CheckoutToken)
            .Select(x => x.OrderId)
            .ToListAsync();

        if (existingIds.Count > 0)
        {
            return RedirectToAction(
                nameof(MultiSuccess),
                new { ids = string.Join(",", existingIds) });
        }


        var cart = await GetCartAsync(model.SelectedIds);

        if (cart == null || !cart.Items.Any())
            return Redirect("/cart.html");



        model.Cart = cart;

        var now = DateTime.UtcNow.AddHours(7);

        var slots = new[]
        {
            "08:00 - 10:00",
            "10:00 - 12:00",
            "13:00 - 15:00",
            "15:00 - 17:00",
            "17:00 - 19:00",
            "19:00 - 21:00"
        };

        if (model.PickupDate.Date < now.Date)
        {
            ModelState.AddModelError(
                nameof(model.PickupDate),
                "Ngày lấy đồ không được nằm trong quá khứ.");
        }

        if (!slots.Contains(model.PickupTimeSlot))
        {
            ModelState.AddModelError(
                nameof(model.PickupTimeSlot),
                "Khung giờ không hợp lệ.");
        }
        else if (model.PickupDate.Date == now.Date)
        {
            var start = TimeSpan.Parse(
                model.PickupTimeSlot.Substring(0, 5));

            if (start <= now.TimeOfDay)
            {
                ModelState.AddModelError(
                    nameof(model.PickupTimeSlot),
                    "Khung giờ lấy đồ đã qua.");
            }
        }

        if (model.PaymentMethod == "VNPay" &&
            !HttpContext.RequestServices
                .GetRequiredService<IConfiguration>()
                .GetValue<bool>("VnPay:Enabled"))
        {
            ModelState.AddModelError(
                nameof(model.PaymentMethod),
                "VNPay đang tạm ngừng. Vui lòng chọn COD.");
        }

        if (model.PaymentMethod != "COD" && model.PaymentMethod != "VNPay")
        {
            ModelState.AddModelError(
                nameof(model.PaymentMethod),
                "Phương thức thanh toán chưa được hỗ trợ.");
        }

        var shops = await _multiShop.QuoteAsync(
            cart, model.VoucherCode);

        model.Shops = shops;
        model.ShippingFee = shops.Sum(x => x.ShippingFee);
        model.Discount = shops.Sum(x => x.Discount);
        model.TotalAmount = shops.Sum(x => x.TotalAmount);

        if (!string.IsNullOrWhiteSpace(model.VoucherCode)
            && !shops.Any(x => x.VoucherApplied))
        {
            ModelState.AddModelError(
                "", "Voucher không áp dụng được cho đơn hàng.");
        }

        await PrepareView();

        if (!ModelState.IsValid)
            return View("Index", model);

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var orders = new List<Order>();

        try
        {
            var duplicateIds = await _db.Orders
                .AsNoTracking()
                .Where(x => x.UserId == userId
                    && x.CheckoutToken == model.CheckoutToken)
                .Select(x => x.OrderId)
                .ToListAsync();

            if (duplicateIds.Count > 0)
            {
                await transaction.RollbackAsync();

                return RedirectToAction(
                    nameof(MultiSuccess),
                    new { ids = string.Join(",", duplicateIds) });
            }

            foreach (var shop in shops)
            {
                var order = new Order
                {
                    UserId = userId,
                    ShopId = shop.ShopId,
                    CheckoutToken = model.CheckoutToken,
                    Status = "Pending",
                    OrderDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                _db.Orders.Add(order);

                var baseFee = _shipping
                    .CalculateShippingFee(shop.Subtotal);

                var code = shop.VoucherApplied
                    ? model.VoucherCode : null;

                var quote = await _vouchers.ApplyToNewOrderAsync(
                    order,
                    code,
                    shop.Subtotal,
                    baseFee);

                if (quote.Error != null ||
                    quote.TotalAmount != shop.TotalAmount ||
                    quote.ShippingFee != shop.ShippingFee ||
                    quote.Discount != shop.Discount)
                {
                    await transaction.RollbackAsync();
                    _db.ChangeTracker.Clear();

                    ModelState.AddModelError(
                        "", quote.Error ??
                        "Chi phí đã thay đổi. Vui lòng kiểm tra lại giỏ hàng.");

                    return View("Index", model);
                }

                foreach (var item in shop.Items)
                {
                    _db.OrderItems.Add(new OrderItem
                    {
                        Order = order,
                        ServiceId = item.ServiceId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    });
                }

                _db.ShippingDetails.Add(new ShippingDetail
                {
                    Order = order,
                    FullName = model.FullName.Trim(),
                    PhoneNumber = model.PhoneNumber.Trim(),
                    Address = model.Address.Trim(),
                    Note = model.Note?.Trim(),
                    PickupDate = model.PickupDate.Date,
                    PickupTimeSlot = model.PickupTimeSlot,
                    ServiceAmount = order.Subtotal,
                    ShippingFee = order.ShippingFee,
                    TotalAmount = order.TotalAmount,
                    CreatedAt = DateTime.UtcNow
                });

                _db.Payments.Add(new Payment
                {
                    Order = order,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = "Unpaid",
                    Amount = order.TotalAmount,
                    CreatedAt = DateTime.UtcNow
                });

                orders.Add(order);
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _db.ChangeTracker.Clear();

            HttpContext.RequestServices
                .GetRequiredService<ILogger<CheckoutController>>()
                .LogError(ex, "Multi-shop checkout failed");

            ModelState.AddModelError(
                "", "Không thể tạo đơn hàng. Vui lòng thử lại.");

            return View("Index", model);
        }

        var purchased = cart.Items
            .ToDictionary(x => x.ServiceId, x => x.Quantity);

        var remainingJson =
            HttpContext.Session.GetString("WashupCart");

        var remaining = string.IsNullOrEmpty(remainingJson)
            ? new List<CartSessionItem>()
            : JsonSerializer.Deserialize<List<CartSessionItem>>(remainingJson)
                ?? new List<CartSessionItem>();

        foreach (var item in remaining)
        {
            if (purchased.TryGetValue(item.ServiceId, out var quantity))
                item.Quantity -= quantity;
        }

        remaining.RemoveAll(x => x.Quantity <= 0);

        HttpContext.Session.SetString(
            "WashupCart",
            JsonSerializer.Serialize(remaining));

        return RedirectToAction(
            nameof(MultiSuccess),
            new { ids = string.Join(",", orders.Select(x => x.OrderId)) });
    }

    [HttpGet]
    public async Task<IActionResult> MultiSuccess(string ids)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
            return Challenge();

        if (string.IsNullOrWhiteSpace(ids) || ids.Length > 2000)
            return BadRequest();

        var orderIds = new List<int>();

        foreach (var value in ids.Split(','))
        {
            if (!int.TryParse(value, out var id) || id <= 0)
                return BadRequest();

            orderIds.Add(id);
        }

        orderIds = orderIds.Distinct().ToList();

        var orders = await _db.Orders
            .AsNoTracking()
            .Include(x => x.Shop)
            .Include(x => x.Payments)
            .Where(x => orderIds.Contains(x.OrderId)
                && x.UserId == userId)
            .ToListAsync();

        if (orders.Count != orderIds.Count)
            return NotFound();

        return View(orders);
    }

[HttpGet]
    public async Task<IActionResult> Success(int id)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        var order = await _db.Orders
            .AsNoTracking()
            .Include(x => x.Shop)
            .FirstOrDefaultAsync(x =>
                x.OrderId == id &&
                x.UserId == userId);

        if (order == null)
            return NotFound();

        return View(order);
    }
}
