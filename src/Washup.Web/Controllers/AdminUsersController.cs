using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminUsersController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminUsersController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string role = "All", string? search = null)
    {
        ViewBag.Total = await _db.Users.CountAsync();

        ViewBag.Admins = await _db.Users
            .CountAsync(x => x.Role == "Admin");

        ViewBag.Sellers = await _db.Users
            .CountAsync(x => x.Role == "Seller");

        ViewBag.Customers = await _db.Users
            .CountAsync(x => x.Role == "Customer");

        var query = _db.Users.AsNoTracking();

        if (new[] { "Admin", "Seller", "Customer" }
            .Contains(role))
        {
            query = query.Where(x => x.Role == role);
        }
        else
        {
            role = "All";
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(x =>
                x.FullName.Contains(search) ||
                x.Email.Contains(search));
        }

        ViewBag.Role = role;
        ViewBag.Search = search;

        return View(await query
            .OrderBy(x => x.UserId)
            .ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == id);

        if (user == null)
            return NotFound();

        ViewBag.OrderCount = await _db.Orders
            .CountAsync(x => x.UserId == id);

        ViewBag.ReviewCount = await _db.Reviews
            .CountAsync(x => x.UserId == id);

        ViewBag.VoteCount = await _db.HelpfulVotes
            .CountAsync(x => x.UserId == id);

        ViewBag.ReportCount = await _db.ReviewReports
            .CountAsync(x => x.UserId == id);

        ViewBag.ShopCount = await _db.Shops
            .CountAsync(x => x.OwnerId == id);

        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, string? returnUrl = null)
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId) &&
            currentUserId == id)
        {
            TempData["Error"] = "Không thể tự khóa tài khoản Admin đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _db.Users.FirstOrDefaultAsync(x => x.UserId == id);
        if (user == null)
            return NotFound();

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        TempData["Success"] = user.IsActive
            ? $"Đã mở khóa tài khoản {user.Email}."
            : $"Đã khóa tài khoản {user.Email}.";

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }
}
