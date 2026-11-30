using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
public class ReviewReportsController : Controller
{
    private readonly ApplicationDbContext _db;

    public ReviewReportsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int reviewId,
        string reason,
        string? description)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
            return Unauthorized();

        var review = await _db.Reviews
            .Include(x => x.OrderItem)
            .FirstOrDefaultAsync(x =>
                x.ReviewId == reviewId &&
                x.Status == "Approved");

        if (review == null)
            return NotFound();

        var serviceId = review.OrderItem.ServiceId;

        var reasons = new[]
        {
            "Spam",
            "Offensive",
            "FalseInformation",
            "Irrelevant",
            "Other"
        };

        if (!reasons.Contains(reason) ||
            (description?.Length ?? 0) > 500 ||
            review.UserId == userId)
        {
            TempData["ReportError"] =
                "Thông tin báo cáo không hợp lệ.";

            return RedirectToAction(
                "Detail", "Services", new { id = serviceId });
        }

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        if (await _db.ReviewReports.AnyAsync(x =>
            x.ReviewId == reviewId &&
            x.UserId == userId))
        {
            TempData["ReportError"] =
                "Bạn đã báo cáo đánh giá này.";
        }
        else
        {
            _db.ReviewReports.Add(new ReviewReport
            {
                ReviewId = reviewId,
                UserId = userId,
                Reason = reason,
                Description = description?.Trim() ?? "",
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["ReportSuccess"] =
                "Đã gửi báo cáo. Admin sẽ xem xét nội dung.";
        }

        return RedirectToAction(
            "Detail", "Services", new { id = serviceId });
    }
}
