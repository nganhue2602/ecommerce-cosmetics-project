using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminReportsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminReportsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string status = "All")
    {
        var query = _db.ReviewReports
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Review)
            .AsQueryable();

        ViewBag.Pending = await _db.ReviewReports
            .CountAsync(x =>
                x.Status == "Pending" ||
                x.Status == "Open");

        ViewBag.Resolved = await _db.ReviewReports
            .CountAsync(x => x.Status == "Resolved");

        ViewBag.Dismissed = await _db.ReviewReports
            .CountAsync(x => x.Status == "Dismissed");

        if (status == "Pending")
            query = query.Where(x =>
                x.Status == "Pending" ||
                x.Status == "Open");
        else if (status == "Resolved" ||
                 status == "Dismissed")
            query = query.Where(x => x.Status == status);

        ViewBag.Status = status;

        return View(await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(
        int id, string decision)
    {
        if (decision != "Resolved" &&
            decision != "Dismissed")
            return BadRequest();

        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var adminId))
            return Unauthorized();

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var report = await _db.ReviewReports
            .Include(x => x.Review)
            .FirstOrDefaultAsync(x => x.ReportId == id);

        if (report == null)
            return NotFound();

        if (report.Status != "Pending" &&
            report.Status != "Open")
            return BadRequest("Report already processed.");

        report.Status = decision;
        report.ProcessedAt = DateTime.UtcNow;
        report.ProcessedBy = adminId;

        if (decision == "Resolved" &&
            report.Review.Status == "Approved")
        {
            report.Review.Status = "Hidden";
            report.Review.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] =
            "Đã xử lý báo cáo thành công.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(
        int reviewId, string replyContent)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var adminId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(replyContent) ||
            replyContent.Length > 1000)
        {
            TempData["Error"] =
                "Phản hồi phải có từ 1 đến 1000 ký tự.";

            return RedirectToAction(
                "Details", "AdminReviews",
                new { id = reviewId });
        }

        if (!await _db.Reviews.AnyAsync(
            x => x.ReviewId == reviewId))
            return NotFound();

        var reply = await _db.AdminReplies
            .FirstOrDefaultAsync(x =>
                x.ReviewId == reviewId);

        if (reply == null)
        {
            _db.AdminReplies.Add(new AdminReply
            {
                ReviewId = reviewId,
                AdminId = adminId,
                ReplyContent = replyContent.Trim(),
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            reply.AdminId = adminId;
            reply.ReplyContent = replyContent.Trim();
            reply.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        TempData["Success"] =
            "Đã lưu phản hồi của quản trị viên.";

        return RedirectToAction(
            "Details", "AdminReviews",
            new { id = reviewId });
    }
}
