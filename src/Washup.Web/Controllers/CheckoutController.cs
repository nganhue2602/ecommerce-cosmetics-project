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
    private readonly ShippingService _shipping = new();

    public CheckoutController(
        ApplicationDbContext db,
        VoucherService vouchers)
    {
        _db = db;
        _vouchers = vouchers;
    }

    private async Task<CartViewModel?> GetCartAsync()
    {
        var json = HttpContext.Session.GetString("WashupCart");

        var cart = string.IsNullOrEmpty(json)
            ? new List<CartSessionItem>()
            : JsonSerializer.Deserialize<List<CartSessionItem>>(json)
                ?? new List<CartSessionItem>();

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

    private void PrepareView()
    {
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

        if (cart.Items.Select(x => x.ShopId)
            .Distinct().Count() != 1)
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

        var shippingFee = _shipping
            .CalculateShippingFee(cart.Subtotal);

        var quote = await _vouchers.QuoteAsync(
            code,
            cart.Subtotal,
            shippingFee);

        var model = new CheckoutViewModel
        {
            FullName = user.FullName,
            Cart = cart,
            VoucherCode = quote.VoucherId.HasValue
                ? code : null,
            ShippingFee = quote.ShippingFee,
            Discount = quote.Discount,
            TotalAmount = quote.TotalAmount
        };

        ViewBag.VoucherError = quote.Error;

        PrepareView();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(
        [Bind("FullName,PhoneNumber,Address,Note,PickupDate,PickupTimeSlot,VoucherCode,PaymentMethod")]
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

        var cart = await GetCartAsync();

        if (cart == null || !cart.Items.Any())
            return Redirect("/cart.html");

        if (cart.Items.Select(x => x.ShopId)
            .Distinct().Count() != 1)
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

        if (model.PaymentMethod != "COD")
        {
            ModelState.AddModelError(
                nameof(model.PaymentMethod),
                "Phương thức thanh toán chưa được hỗ trợ.");
        }

        var shippingFee = _shipping
            .CalculateShippingFee(cart.Subtotal);

        var preview = await _vouchers.QuoteAsync(
            model.VoucherCode,
            cart.Subtotal,
            shippingFee);

        model.ShippingFee = preview.ShippingFee;
        model.Discount = preview.Discount;
        model.TotalAmount = preview.TotalAmount;

        if (preview.Error != null)
            ModelState.AddModelError("", preview.Error);

        PrepareView();

        if (!ModelState.IsValid)
            return View("Index", model);

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                UserId = userId,
                ShopId = cart.Items.First().ShopId,
                Status = "Pending",
                OrderDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _db.Orders.Add(order);

            var quote = await _vouchers.ApplyToNewOrderAsync(
                order,
                model.VoucherCode,
                cart.Subtotal,
                shippingFee);

            if (quote.Error != null)
            {
                await transaction.RollbackAsync();
                _db.ChangeTracker.Clear();

                ModelState.AddModelError("", quote.Error);

                return View("Index", model);
            }

            foreach (var item in cart.Items)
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
                PaymentMethod = "COD",
                PaymentStatus = "Unpaid",
                Amount = order.TotalAmount,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            HttpContext.Session.Remove("WashupCart");

            return RedirectToAction(
                nameof(Success),
                new { id = order.OrderId });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _db.ChangeTracker.Clear();

            HttpContext.RequestServices
                .GetRequiredService<ILogger<CheckoutController>>()
                .LogError(ex, "Checkout failed");

            ModelState.AddModelError(
                "",
                "Không thể tạo đơn hàng. Vui lòng thử lại.");

            return View("Index", model);
        }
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


