using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Services;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Seller")]
public class SellerOrdersController : Controller
{
    private readonly ApplicationDbContext _db;

    public SellerOrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string status = "All",
        string? search = null)
    {
        if (!TryGetCurrentUserId(out var sellerId))
            return Challenge();

        var myShops = await _db.Shops
            .AsNoTracking()
            .Where(s => s.OwnerId == sellerId)
            .OrderBy(s => s.ShopName)
            .ToListAsync();

        var query = _db.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Shop)
            .Include(x => x.Payments)
            .Where(x => x.Shop.OwnerId == sellerId);

        if (OrderStatusHelper.AllStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
        {
            var matched = OrderStatusHelper.AllStatuses.First(
                s => string.Equals(s, status, StringComparison.OrdinalIgnoreCase));
            query = query.Where(x => x.Status == matched);
            status = matched;
        }
        else
        {
            status = "All";
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            var hasId = int.TryParse(search.TrimStart('#'), out var orderId);
            query = query.Where(x =>
                (hasId && x.OrderId == orderId) ||
                x.User.FullName.Contains(search) ||
                x.User.Email.Contains(search) ||
                x.Shop.ShopName.Contains(search));
        }

        ViewBag.Status = status;
        ViewBag.Search = search;
        ViewBag.MyShops = myShops;

        var sellerOrdersBase = _db.Orders
            .AsNoTracking()
            .Where(x => x.Shop.OwnerId == sellerId);

        ViewBag.TotalOrders = await sellerOrdersBase.CountAsync();
        ViewBag.PendingOrders = await sellerOrdersBase.CountAsync(x => x.Status == "Pending");
        ViewBag.ActiveOrders = await sellerOrdersBase.CountAsync(x =>
            x.Status == "Confirmed" || x.Status == "PickedUp" ||
            x.Status == "Processing" || x.Status == "Delivering");
        ViewBag.CompletedOrders = await sellerOrdersBase.CountAsync(x => x.Status == "Completed");

        var orders = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.OrderId)
            .ToListAsync();

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!TryGetCurrentUserId(out var sellerId))
            return Challenge();

        var order = await _db.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Shop)
            .Include(x => x.Voucher)
            .Include(x => x.ShippingDetail)
            .Include(x => x.Payments)
            .Include(x => x.OrderItems)
                .ThenInclude(x => x.Service)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        if (order == null)
            return NotFound();

        if (order.Shop.OwnerId != sellerId)
            return Forbid();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id,
        string newStatus,
        string? cancelReason = null, bool codCollected = false)
    {
        if (!TryGetCurrentUserId(out var sellerId))
            return Challenge();

        var order = await _db.Orders
            .Include(x => x.Shop)
            .Include(x => x.ShippingDetail)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        if (order == null)
            return NotFound();

        if (order.Shop.OwnerId != sellerId)
            return Forbid();

        newStatus = OrderStatusHelper.AllStatuses
            .FirstOrDefault(x => string.Equals(
                x, newStatus?.Trim(),
                StringComparison.OrdinalIgnoreCase)) ?? "";

        // VNPay fulfillment guard
        var onlinePayments = order.Payments
            .Where(x => x.PaymentMethod == "VNPay")
            .ToList();

        if (onlinePayments.Any())
        {
            var paid = onlinePayments.Any(
                x => x.PaymentStatus == "Paid");

            var pending = onlinePayments.Any(
                x => x.PaymentStatus == "Pending");

            if ((!paid && newStatus != "Cancelled") ||
                (newStatus == "Cancelled" && (paid || pending)))
            {
                return BadRequest(
                    "Đơn VNPay chưa đủ điều kiện xử lý. Vui lòng kiểm tra trạng thái thanh toán.");
            }
        }

        var unpaidCod = order.Payments
            .Where(x => x.PaymentMethod == "COD" &&
                        x.PaymentStatus == "Unpaid")
            .ToList();

        if (newStatus == "Completed" &&
            unpaidCod.Any() && !codCollected)
        {
            TempData["Error"] =
                "Vui long xac nhan da thu tien COD.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!OrderStatusHelper.TryApplyTransition(order, newStatus, cancelReason, out var error))
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new { id });
        }

        if (newStatus == "Completed" && codCollected)
        {
            foreach (var payment in unpaidCod)
            {
                payment.PaymentStatus = "Paid";
                payment.PaidAt = DateTime.UtcNow;
                payment.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật đơn hàng #{order.OrderId} sang trạng thái '{OrderStatusHelper.GetLabel(order.Status)}'.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCondition(
        int id, string? before, string? after)
    {
        if (!TryGetCurrentUserId(out var sellerId))
            return Challenge();

        if (!await _db.Users.AnyAsync(x =>
            x.UserId == sellerId && x.IsActive))
            return Forbid();

        var order = await _db.Orders
            .Include(x => x.Shop)
            .FirstOrDefaultAsync(x =>
                x.OrderId == id &&
                x.Shop.OwnerId == sellerId);

        if (order == null) return NotFound();

        if ((before?.Length ?? 0) > 1000 ||
            (after?.Length ?? 0) > 1000)
            return BadRequest("Ghi chu qua dai.");

        if (order.Status == "PickedUp")
        {
            order.BeforeWashCondition = before?.Trim();
        }
        else if (order.Status == "Processing" ||
                 order.Status == "Delivering")
        {
            order.AfterWashCondition = after?.Trim();
        }
        else
        {
            return BadRequest("Trang thai don khong phu hop.");
        }

        order.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }
}
