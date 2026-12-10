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
}
