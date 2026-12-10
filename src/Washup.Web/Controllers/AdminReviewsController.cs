using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminReviewsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminReviewsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string status = "All")
    {
        var query = _db.Reviews
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.OrderItem)
            .ThenInclude(x => x.Service)
            .ThenInclude(x => x.Shop)
            .AsQueryable();

        var allowed = new[]
        {
            "All", "Pending", "Approved",
            "Rejected", "Hidden"
        };

        if (!allowed.Contains(status))
            status = "All";

        if (status != "All")
            query = query.Where(x => x.Status == status);

        ViewBag.Status = status;

        ViewBag.OpenReports = await _db.ReviewReports
            .CountAsync(x => x.Status == "Pending" ||
                             x.Status == "Open");

        ViewBag.Pending = await _db.Reviews
            .CountAsync(x => x.Status == "Pending");

        ViewBag.Approved = await _db.Reviews
            .CountAsync(x => x.Status == "Approved");

        ViewBag.Rejected = await _db.Reviews
            .CountAsync(x => x.Status == "Rejected");

        ViewBag.Hidden = await _db.Reviews
            .CountAsync(x => x.Status == "Hidden");

        var reviews = await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(reviews);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        ViewBag.ReviewImages = await _db.ReviewImages
            .AsNoTracking()
            .Where(x => x.ReviewId == id)
            .ToListAsync();
        var review = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.OrderItem)
            .ThenInclude(x => x.Service)
            .ThenInclude(x => x.Shop)
            .SingleOrDefaultAsync(x => x.ReviewId == id);

        if (review == null)
            return NotFound();

        ViewBag.AdminReply = await _db.AdminReplies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ReviewId == id);

        return View(review);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Approve(int id)
    {
        return ChangeStatus(id, "Pending", "Approved");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(int id)
    {
        return ChangeStatus(id, "Pending", "Rejected");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Hide(int id)
    {
        return ChangeStatus(id, "Approved", "Hidden");
    }

    private async Task<IActionResult> ChangeStatus(
        int id, string expectedStatus, string newStatus)
    {
        var now = DateTime.UtcNow;

        var affected = await _db.Reviews
            .Where(x => x.ReviewId == id &&
                        x.Status == expectedStatus)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, newStatus)
                .SetProperty(x => x.UpdatedAt, now));

        if (affected == 0)
        {
            TempData["Error"] =
                "Đánh giá không tồn tại hoặc trạng thái không hợp lệ.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] =
            $"Đã cập nhật đánh giá #{id} sang {newStatus}.";

        return RedirectToAction(nameof(Index));
    }
}




