using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

public class MembershipController : Controller
{
    private readonly ApplicationDbContext _db;

    public MembershipController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int CurrentId =>
        int.TryParse(User.FindFirstValue(
            ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private Task<bool> Active() =>
        _db.Users.AnyAsync(x =>
            x.UserId == CurrentId && x.IsActive);

    [HttpGet]
    public async Task<IActionResult> Index(
        string type = "monthly")
    {
        if (type != "monthly" &&
            type != "visits" &&
            type != "family")
            return NotFound();

        ViewBag.PackageType = type;

        return View(await _db.Shops
            .AsNoTracking()
            .Where(x => x.IsActive && x.Owner.IsActive)
            .OrderBy(x => x.ShopName)
            .ToListAsync());
    }

    [Authorize(Roles = "Customer")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Subscribe(
        int shopId, string planCode)
    {
        if (!await Active()) return Forbid();

        var shop = await _db.Shops.AnyAsync(x =>
            x.ShopId == shopId &&
            x.IsActive && x.Owner.IsActive);

        if (!shop) return NotFound();

        var plan = planCode switch
        {
            "MONTHLY" => ("Monthly Basic", 399000m, 20, "kg", 30),
            "FLEX5" => ("Flex 5", 199000m, 5, "luot", 30),
            "FLEX10" => ("Flex 10", 379000m, 10, "luot", 60),
            "FLEX15" => ("Flex 15", 549000m, 15, "luot", 90),
            "FAMILY" => ("Family Plus", 699000m, 40, "kg", 30),
            _ => ("", 0m, 0, "", 0)
        };

        if (plan.Item2 == 0) return BadRequest();

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var now = DateTime.UtcNow;

        var exists = await _db.MembershipSubscriptions
            .AnyAsync(x =>
                x.CustomerId == CurrentId &&
                x.ShopId == shopId &&
                x.PlanCode == planCode &&
                (x.Status == "Pending" ||
                 (x.Status == "Active" && x.ExpiresAt > now)));

        if (exists)
        {
            TempData["MembershipMessage"] =
                "Ban da dang ky goi nay.";
            return RedirectToAction(nameof(MyPlans));
        }

        _db.MembershipSubscriptions.Add(
            new MembershipSubscription
            {
                CustomerId = CurrentId,
                ShopId = shopId,
                PlanCode = planCode,
                PlanName = plan.Item1,
                Price = plan.Item2,
                Allowance = plan.Item3,
                Unit = plan.Item4,
                DurationDays = plan.Item5,
                Status = "Pending"
            });

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["MembershipMessage"] =
            "Dang ky thanh cong. Cho tiem xac nhan.";

        return RedirectToAction(nameof(MyPlans));
    }

    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> MyPlans()
    {
        if (!await Active()) return Forbid();

        return View("Subscriptions",
            await _db.MembershipSubscriptions
                .AsNoTracking()
                .Include(x => x.Shop)
                .Include(x => x.Customer)
                .Where(x => x.CustomerId == CurrentId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync());
    }

    [Authorize(Roles = "Seller")]
    public async Task<IActionResult> Manage()
    {
        if (!await Active()) return Forbid();

        return View("Subscriptions",
            await _db.MembershipSubscriptions
                .AsNoTracking()
                .Include(x => x.Shop)
                .Include(x => x.Customer)
                .Where(x => x.Shop.OwnerId == CurrentId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync());
    }

    [Authorize(Roles = "Seller")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        if (!await Active()) return Forbid();

        var now = DateTime.UtcNow;

        var plan = await _db.MembershipSubscriptions
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.MembershipSubscriptionId == id &&
                x.Shop.OwnerId == CurrentId &&
                x.Shop.IsActive &&
                x.Customer.IsActive &&
                x.Status == "Pending");

        if (plan == null) return NotFound();

        var expiry = now.AddDays(plan.DurationDays);

        var affected = await _db.MembershipSubscriptions
            .Where(x =>
                x.MembershipSubscriptionId == id &&
                x.Shop.OwnerId == CurrentId &&
                x.Shop.IsActive &&
                x.Customer.IsActive &&
                x.Status == "Pending")
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, "Active")
                .SetProperty(x => x.StartedAt, now)
                .SetProperty(x => x.ExpiresAt, expiry));

        if (affected != 1) return Conflict();

        return RedirectToAction(nameof(Manage));
    }
}
