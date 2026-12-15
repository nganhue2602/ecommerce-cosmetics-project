using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Services;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminOrdersController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminOrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string status = "All",
        string? search = null,
        int? shopId = null)
    {
        var query = _db.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Shop)
            .Include(x => x.Payments)
            .AsQueryable();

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

        if (shopId.HasValue && shopId.Value > 0)
        {
            query = query.Where(x => x.ShopId == shopId.Value);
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
        ViewBag.ShopId = shopId;
        ViewBag.Shops = new SelectList(
            await _db.Shops.AsNoTracking().OrderBy(s => s.ShopName).ToListAsync(),
            "ShopId",
            "ShopName",
            shopId);

        ViewBag.TotalOrders = await _db.Orders.CountAsync();
        ViewBag.PendingOrders = await _db.Orders.CountAsync(x => x.Status == "Pending");
        ViewBag.ActiveOrders = await _db.Orders.CountAsync(x =>
            x.Status == "Confirmed" || x.Status == "PickedUp" ||
            x.Status == "Processing" || x.Status == "Delivering");
        ViewBag.CompletedOrders = await _db.Orders.CountAsync(x => x.Status == "Completed");

        var orders = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.OrderId)
            .ToListAsync();

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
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

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id,
        string newStatus,
        string? cancelReason = null, bool codCollected = false)
    {
        var order = await _db.Orders
            .Include(x => x.ShippingDetail)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        if (order == null)
            return NotFound();

        newStatus = OrderStatusHelper.AllStatuses
            .FirstOrDefault(x => string.Equals(
                x, newStatus?.Trim(),
                StringComparison.OrdinalIgnoreCase)) ?? "";

        var unpaidCod = order.Payments
            .Where(x => x.PaymentMethod == "COD" &&
                        x.PaymentStatus == "Unpaid")
            .ToList();

        if (newStatus == "Completed" &&
            unpaidCod.Any() && !codCollected)
        {
            TempData["Error"] =
                "Vui lòng xác nhận đã thu tiền COD.";
            return RedirectToAction(nameof(Details), new { id });
        }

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
}
