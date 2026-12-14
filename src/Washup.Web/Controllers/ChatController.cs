using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer,Seller")]
public class ChatController : Controller
{
    private readonly ApplicationDbContext _db;

    public ChatController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int CurrentId =>
        int.TryParse(User.FindFirstValue(
            ClaimTypes.NameIdentifier), out var id)
            ? id : 0;

    private bool Seller => User.IsInRole("Seller");

    private Task<bool> Active() =>
        _db.Users.AnyAsync(x =>
            x.UserId == CurrentId && x.IsActive);

    private async Task<bool> Allowed(
        int shopId, int customerId)
    {
        if (!await Active()) return false;

        if (!Seller && customerId != CurrentId)
            return false;

        return await _db.Shops.AnyAsync(x =>
            x.ShopId == shopId &&
            x.IsActive &&
            x.Owner.IsActive &&
            (!Seller || x.OwnerId == CurrentId))
            && await _db.Users.AnyAsync(x =>
                x.UserId == customerId &&
                x.Role == "Customer" &&
                x.IsActive);
    }

    private IQueryable<ChatMessage> MyMessages()
    {
        return _db.ChatMessages.Where(x =>
            x.Shop.IsActive &&
            x.Shop.Owner.IsActive &&
            x.Customer.IsActive &&
            (Seller
                ? x.Shop.OwnerId == CurrentId
                : x.CustomerId == CurrentId));
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int shopId = 0, int customerId = 0)
    {
        if (!await Active()) return Forbid();

        if (!Seller) customerId = CurrentId;

        if (shopId > 0 &&
            !await Allowed(shopId, customerId))
            return NotFound();

        ViewBag.ShopId = shopId;
        ViewBag.CustomerId = customerId;
        ViewBag.IsSeller = Seller;

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Threads()
    {
        if (!await Active()) return Forbid();

        var items = await MyMessages()
            .AsNoTracking()
            .GroupBy(x => new
            {
                x.ShopId,
                x.CustomerId,
                x.Shop.ShopName,
                x.Customer.FullName
            })
            .Select(g => new
            {
                shopId = g.Key.ShopId,
                customerId = g.Key.CustomerId,
                name = Seller
                    ? g.Key.FullName
                    : g.Key.ShopName,
                lastMessage = g
                    .OrderByDescending(x => x.ChatMessageId)
                    .Select(x => x.Content)
                    .FirstOrDefault(),
                lastId = g.Max(x => x.ChatMessageId),
                unread = g.Count(x =>
                    x.FromSeller != Seller &&
                    x.ReadAt == null)
            })
            .OrderByDescending(x => x.lastId)
            .Take(100)
            .ToListAsync();

        return Json(items);
    }

    [HttpGet]
    public async Task<IActionResult> Messages(
        int shopId, int customerId, int afterId = 0)
    {
        if (!Seller) customerId = CurrentId;

        if (!await Allowed(shopId, customerId))
            return NotFound();

        var query = _db.ChatMessages.AsNoTracking()
            .Where(x =>
                x.ShopId == shopId &&
                x.CustomerId == customerId);

        var rows = afterId > 0
            ? await query
                .Where(x => x.ChatMessageId > afterId)
                .OrderBy(x => x.ChatMessageId)
                .Take(100)
                .ToListAsync()
            : await query
                .OrderByDescending(x => x.ChatMessageId)
                .Take(100)
                .ToListAsync();

        var name = Seller
            ? await _db.Users
                .Where(x => x.UserId == customerId)
                .Select(x => x.FullName)
                .FirstAsync()
            : await _db.Shops
                .Where(x => x.ShopId == shopId)
                .Select(x => x.ShopName)
                .FirstAsync();

        return Json(new
        {
            name,
            messages = rows
                .OrderBy(x => x.ChatMessageId)
                .Select(x => new
                {
                    id = x.ChatMessageId,
                    text = x.Content,
                    mine = x.FromSeller == Seller,
                    createdAt = DateTime.SpecifyKind(
                        x.CreatedAt, DateTimeKind.Utc)
                })
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(
        int shopId, int customerId, int lastId)
    {
        if (!Seller) customerId = CurrentId;

        if (!await Allowed(shopId, customerId))
            return NotFound();

        await _db.ChatMessages
            .Where(x =>
                x.ShopId == shopId &&
                x.CustomerId == customerId &&
                x.ChatMessageId <= lastId &&
                x.FromSeller != Seller &&
                x.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(
                x => x.ReadAt, DateTime.UtcNow));

        return Ok();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(
        int shopId, int customerId, string? content)
    {
        if (!Seller) customerId = CurrentId;

        if (!await Allowed(shopId, customerId))
            return NotFound();

        content = content?.Trim();

        if (string.IsNullOrEmpty(content) ||
            content.Length > 2000)
            return BadRequest("Tin nhan khong hop le.");

        if (Seller && !await _db.ChatMessages.AnyAsync(x =>
            x.ShopId == shopId &&
            x.CustomerId == customerId &&
            !x.FromSeller))
            return Forbid();

        var since = DateTime.UtcNow.AddMinutes(-1);

        if (await MyMessages().CountAsync(x =>
            x.FromSeller == Seller &&
            x.CreatedAt >= since) >= 30)
            return StatusCode(429, "Gui tin qua nhanh.");

        _db.ChatMessages.Add(new ChatMessage
        {
            ShopId = shopId,
            CustomerId = customerId,
            FromSeller = Seller,
            Content = content,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> Unread()
    {
        if (!await Active()) return Forbid();

        var count = await MyMessages().CountAsync(x =>
            x.FromSeller != Seller &&
            x.ReadAt == null);

        return Json(new { count });
    }
}
