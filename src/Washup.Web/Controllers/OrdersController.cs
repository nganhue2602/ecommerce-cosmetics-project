using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _db;

    public OrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Challenge();
        }

        var orders = await _db.Orders
            .AsNoTracking()
            .Include(x => x.Shop)
            .Include(x => x.Payments)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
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
            .Include(x => x.Voucher)
            .Include(x => x.ShippingDetail)
            .Include(x => x.Payments)
            .Include(x => x.OrderItems)
                .ThenInclude(x => x.Service)
            .FirstOrDefaultAsync(x =>
                x.OrderId == id &&
                x.UserId == userId);

        if (order == null)
            return NotFound();

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(
        int id, string? cancelReason)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
            return Challenge();

        if (!await _db.Users.AnyAsync(x =>
            x.UserId == userId && x.IsActive))
            return Forbid();

        var reason = string.IsNullOrWhiteSpace(cancelReason)
            ? "Khách hàng yêu cầu hủy đơn."
            : cancelReason.Trim();

        if (reason.Length > 300)
            return BadRequest("Lý do hủy quá dài.");

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var now = DateTime.UtcNow;

        var affected = await _db.Orders
            .Where(x => x.OrderId == id &&
                x.UserId == userId &&
                x.Status == "Pending" &&
                x.Payments.Any() &&
                x.Payments.All(p =>
                    p.PaymentMethod == "COD" &&
                    p.PaymentStatus == "Unpaid"))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, "Cancelled")
                .SetProperty(x => x.CancelReason, reason)
                .SetProperty(x => x.CancelledAt, now)
                .SetProperty(x => x.UpdatedAt, now));

        if (affected != 1)
        {
            await transaction.RollbackAsync();

            TempData["CancelError"] =
                "Đơn hàng không đủ điều kiện tự hủy.";

            return RedirectToAction(nameof(Details), new { id });
        }

        await _db.Payments
            .Where(x => x.OrderId == id &&
                x.PaymentMethod == "COD" &&
                x.PaymentStatus == "Unpaid")
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.PaymentStatus, "Cancelled")
                .SetProperty(x => x.UpdatedAt, now));

        var voucherId = await _db.Orders
            .Where(x => x.OrderId == id && x.UserId == userId)
            .Select(x => x.VoucherId)
            .SingleAsync();

        if (voucherId.HasValue)
        {
            await _db.Vouchers
                .Where(x => x.VoucherId == voucherId.Value &&
                            x.UsedCount > 0)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.UsedCount,
                                 x => x.UsedCount - 1));
        }

        await transaction.CommitAsync();

        TempData["CancelSuccess"] =
            "Đã hủy đơn hàng thành công.";

        return RedirectToAction(nameof(Details), new { id });
    }
}
