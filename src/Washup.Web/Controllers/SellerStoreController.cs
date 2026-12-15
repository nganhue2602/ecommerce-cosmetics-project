using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Seller")]
public class SellerStoreController : Controller
{
    private readonly ApplicationDbContext _db;

    public SellerStoreController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int CurrentId =>
        int.TryParse(User.FindFirstValue(
            ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private Task<bool> Active() =>
        _db.Users.AnyAsync(x =>
            x.UserId == CurrentId && x.IsActive);

    public async Task<IActionResult> Index()
    {
        if (!await Active()) return Forbid();

        ViewBag.Shops = await _db.Shops.AsNoTracking()
            .Where(x => x.OwnerId == CurrentId)
            .ToListAsync();

        return View(await _db.Services.AsNoTracking()
            .Include(x => x.Shop)
            .Where(x => x.Shop.OwnerId == CurrentId)
            .ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveShop(
        int id, string name, string address,
        string phone, string? description)
    {
        if (!await Active()) return Forbid();

        var shop = await _db.Shops.FirstOrDefaultAsync(x =>
            x.ShopId == id && x.OwnerId == CurrentId);

        if (shop == null) return NotFound();

        name = name?.Trim() ?? "";
        address = address?.Trim() ?? "";
        phone = phone?.Trim() ?? "";

        if (name.Length == 0 || name.Length > 150 ||
            address.Length == 0 || address.Length > 300 ||
            phone.Length == 0 || phone.Length > 15 ||
            (description?.Length ?? 0) > 1000)
            return BadRequest("Thong tin tiem khong hop le.");

        if (shop.Address != address)
        {
            shop.Latitude = null;
            shop.Longitude = null;
        }

        shop.ShopName = name;
        shop.Address = address;
        shop.Phone = phone;
        shop.Description = description;
        shop.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveService(
        int id, int shopId, string name,
        decimal price, string? description, string? unit)
    {
        if (!await Active()) return Forbid();
        if (!ModelState.IsValid) return BadRequest();

        var shop = await _db.Shops.FirstOrDefaultAsync(x =>
            x.ShopId == shopId &&
            x.OwnerId == CurrentId && x.IsActive);

        if (shop == null) return NotFound();

        name = name?.Trim() ?? "";

        if (name.Length == 0 || name.Length > 150 ||
            price < 0.01m || price > 100000000m ||
            (description?.Length ?? 0) > 1000 ||
            (unit?.Length ?? 0) > 30)
            return BadRequest("Thong tin dich vu khong hop le.");

        Service service;

        if (id == 0)
        {
            service = new Service { ShopId = shopId };
            _db.Services.Add(service);
        }
        else
        {
            var existing = await _db.Services
                .FirstOrDefaultAsync(x =>
                    x.ServiceId == id &&
                    x.ShopId == shopId &&
                    x.Shop.OwnerId == CurrentId);

            if (existing == null) return NotFound();
            service = existing;
        }

        service.ServiceName = name;
        service.Price = price;
        service.Description = description ?? "";
        service.Unit = unit;
        service.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterShop(
        string name, string address, string phone,
        string? description)
    {
        if (!await Active()) return Forbid();

        name = name?.Trim() ?? "";
        address = address?.Trim() ?? "";
        phone = phone?.Trim() ?? "";

        if (name.Length == 0 || name.Length > 150 ||
            address.Length == 0 || address.Length > 300 ||
            phone.Length == 0 || phone.Length > 15 ||
            (description?.Length ?? 0) > 1000)
            return BadRequest("Thông tin tiệm không hợp lệ.");

        _db.Shops.Add(new Shop
        {
            OwnerId = CurrentId,
            ShopName = name,
            Address = address,
            Phone = phone,
            Description = description,
            IsActive = false,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        TempData["Success"] =
            "Đã gửi đăng ký tiệm. Vui lòng chờ Admin duyệt.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PauseService(int id)
    {
        if (!await Active()) return Forbid();

        var service = await _db.Services
            .FirstOrDefaultAsync(x =>
                x.ServiceId == id &&
                x.Shop.OwnerId == CurrentId);

        if (service == null) return NotFound();

        service.IsActive = false;
        service.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
