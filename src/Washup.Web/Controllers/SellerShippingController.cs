
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Services;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Seller")]
public class SellerShippingController : Controller
{
    private readonly ApplicationDbContext _db;

    public SellerShippingController(ApplicationDbContext db)
    {
        _db = db;
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out userId);
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string status = "All",
        string? search = null)
    {
        if (!TryGetCurrentUserId(out var sellerId))
            return Challenge();

        var query = _db.Orders
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Shop)
            .Include(x => x.ShippingDetail)
            .Where(x =>
                x.Shop.OwnerId == sellerId &&
                x.ShippingDetail != null);

        if (OrderStatusHelper.AllStatuses.Contains(
            status, StringComparer.OrdinalIgnoreCase))
        {
            var matchedStatus = OrderStatusHelper.AllStatuses.First(
                x => string.Equals(
                    x, status, StringComparison.OrdinalIgnoreCase));

            query = query.Where(x => x.Status == matchedStatus);
            status = matchedStatus;
        }
        else
        {
            status = "All";
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            var hasId = int.TryParse(
                search.TrimStart('#'), out var orderId);

            query = query.Where(x =>
                (hasId && x.OrderId == orderId) ||
                x.User.FullName.Contains(search) ||
                x.User.Email.Contains(search) ||
                x.ShippingDetail!.FullName.Contains(search) ||
                x.ShippingDetail.PhoneNumber.Contains(search) ||
                x.ShippingDetail.Address.Contains(search));
        }

        ViewBag.Status = status;
        ViewBag.Search = search;
        ViewBag.AllStatuses = OrderStatusHelper.AllStatuses;
        ViewBag.TotalOrders = await _db.Orders
            .CountAsync(x =>
                x.Shop.OwnerId == sellerId &&
                x.ShippingDetail != null);

        var orders = await query
            .OrderBy(x => x.ShippingDetail!.PickupDate)
            .ThenBy(x => x.OrderId)
            .ToListAsync();

        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id,
        string newStatus,
        string? cancelReason = null)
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

        if (order.ShippingDetail == null)
        {
            TempData["Error"] =
                "Đơn hàng chưa có thông tin giao nhận.";

            return RedirectToAction(nameof(Index));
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

        if (!OrderStatusHelper.TryApplyTransition(
            order, newStatus, cancelReason, out var error))
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }

        await _db.SaveChangesAsync();

        TempData["Success"] =
            $"Đã cập nhật giao nhận đơn #{order.OrderId} thành " +
            $"'{OrderStatusHelper.GetLabel(order.Status)}'.";

        return RedirectToAction(nameof(Index));
    }
}
