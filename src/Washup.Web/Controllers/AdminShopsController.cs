
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminShopsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminShopsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search = null, string status = "All")
    {
        var query = _db.Shops
            .Include(x => x.Owner)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x =>
                x.ShopName.Contains(search) ||
                x.Address.Contains(search) ||
                x.Phone.Contains(search));
        }

        if (status == "Active")
            query = query.Where(x => x.IsActive);
        else if (status == "Inactive")
            query = query.Where(x => !x.IsActive);
        else
            status = "All";

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Total = await _db.Shops.CountAsync();
        ViewBag.Active = await _db.Shops.CountAsync(x => x.IsActive);
        ViewBag.Inactive = await _db.Shops.CountAsync(x => !x.IsActive);

        return View(await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync());
    }

    private async Task LoadOwnersAsync()
    {
        ViewBag.Owners = new SelectList(
            await _db.Users.AsNoTracking()
                .Where(x => x.Role == "Seller" && x.IsActive)
                .OrderBy(x => x.FullName)
                .ToListAsync(),
            "UserId", "FullName");
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOwnersAsync();
        return View(new Shop());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Shop model)
    {
        ModelState.Remove(nameof(model.Owner));

        model.ShopName = model.ShopName?.Trim() ?? "";
        model.Address = model.Address?.Trim() ?? "";
        model.Phone = model.Phone?.Trim() ?? "";

        var owner = await _db.Users.FindAsync(model.OwnerId);

        if (owner == null || owner.Role != "Seller" || !owner.IsActive)
        {
            ModelState.AddModelError(nameof(model.OwnerId),
                "Vui lòng chọn tài khoản người bán đang hoạt động.");
        }

        if (model.Latitude.HasValue != model.Longitude.HasValue ||
            (model.Latitude.HasValue &&
             !double.IsFinite(model.Latitude.Value)) ||
            (model.Longitude.HasValue &&
             !double.IsFinite(model.Longitude.Value)))
        {
            ModelState.AddModelError(nameof(model.Latitude),
                "Vui long nhap day du toa do hop le.");
        }

        if (!ModelState.IsValid)
        {
            await LoadOwnersAsync();
            return View(model);
        }

        model.Owner = owner!;
        model.IsActive = true;
        model.CreatedAt = DateTime.UtcNow;

        _db.Shops.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Thêm cửa hàng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var shop = await _db.Shops.FindAsync(id);

        if (shop == null)
            return NotFound();

        await LoadOwnersAsync();
        return View(shop);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Shop model)
    {
        if (id != model.ShopId)
            return BadRequest();

        var shop = await _db.Shops.FindAsync(id);

        if (shop == null)
            return NotFound();

        ModelState.Remove(nameof(model.Owner));

        model.ShopName = model.ShopName?.Trim() ?? "";
        model.Address = model.Address?.Trim() ?? "";
        model.Phone = model.Phone?.Trim() ?? "";

        var owner = await _db.Users.FindAsync(model.OwnerId);

        if (owner == null || owner.Role != "Seller")
        {
            ModelState.AddModelError(nameof(model.OwnerId),
                "Vui lòng chọn tài khoản người bán hợp lệ.");
        }

        if (model.Latitude.HasValue != model.Longitude.HasValue ||
            (model.Latitude.HasValue &&
             !double.IsFinite(model.Latitude.Value)) ||
            (model.Longitude.HasValue &&
             !double.IsFinite(model.Longitude.Value)))
        {
            ModelState.AddModelError(nameof(model.Latitude),
                "Vui long nhap day du toa do hop le.");
        }

        if (!ModelState.IsValid)
        {
            await LoadOwnersAsync();
            return View(model);
        }

        shop.OwnerId = model.OwnerId;
        shop.ShopName = model.ShopName;
        shop.Description = model.Description;
        shop.Address = model.Address;
        shop.Latitude = model.Latitude;
        shop.Longitude = model.Longitude;
        shop.Phone = model.Phone;
        shop.Email = model.Email;
        shop.LogoUrl = model.LogoUrl;
        shop.OpeningTime = model.OpeningTime;
        shop.ClosingTime = model.ClosingTime;
        shop.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Cập nhật cửa hàng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var shop = await _db.Shops.FindAsync(id);

        if (shop == null)
            return NotFound();

        shop.IsActive = !shop.IsActive;
        shop.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = shop.IsActive
            ? "Đã kích hoạt cửa hàng."
            : "Đã ngừng hoạt động cửa hàng.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var shop = await _db.Shops
            .FirstOrDefaultAsync(x => x.ShopId == id);

        if (shop == null)
            return NotFound();

        // Kiểm tra cửa hàng còn dịch vụ liên kết không.
        var hasServices = await _db.Services
            .AnyAsync(x => x.ShopId == id);

        // Kiểm tra cửa hàng đã phát sinh đơn hàng chưa.
        var hasOrders = await _db.Orders
            .AnyAsync(x => x.ShopId == id);

        if (hasServices || hasOrders)
        {
            TempData["Error"] =
                "Không thể xóa cửa hàng vì vẫn còn dịch vụ hoặc đơn hàng liên kết. Bạn có thể ngừng hoạt động cửa hàng này.";

            return RedirectToAction(nameof(Index));
        }

        _db.Shops.Remove(shop);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Xóa cửa hàng thành công.";

        return RedirectToAction(nameof(Index));
    }
}
