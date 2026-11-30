using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
public class HelpfulVotesController : Controller
{
    private readonly ApplicationDbContext _db;

    public HelpfulVotesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int reviewId)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
            return Unauthorized();

        var review = await _db.Reviews
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ReviewId == reviewId &&
                x.Status == "Approved");

        if (review == null)
            return NotFound();

        if (review.UserId == userId)
            return BadRequest(new
            {
                message = "Bạn không thể bình chọn đánh giá của mình."
            });

        var vote = await _db.HelpfulVotes
            .FirstOrDefaultAsync(x =>
                x.ReviewId == reviewId &&
                x.UserId == userId);

        var voted = vote == null;

        if (vote == null)
        {
            _db.HelpfulVotes.Add(new HelpfulVote
            {
                ReviewId = reviewId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            _db.HelpfulVotes.Remove(vote);
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Không thể cập nhật. Vui lòng tải lại trang."
            });
        }

        var count = await _db.HelpfulVotes
            .CountAsync(x => x.ReviewId == reviewId);

        return Json(new
        {
            voted,
            count
        });
    }
}
