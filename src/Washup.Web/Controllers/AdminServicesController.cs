
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminServicesController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminServicesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search = null, string status = "All")
    {
        var query = _db.Services
            .Include(x => x.Shop)
            .Include(x => x.ServiceCategory)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(x =>
                x.ServiceName.Contains(search) ||
                x.Shop.ShopName.Contains(search) ||
                (x.ServiceCategory != null &&
                 x.ServiceCategory.CategoryName.Contains(search)));
        }

        if (status == "Active")
            query = query.Where(x => x.IsActive);
        else if (status == "Inactive")
            query = query.Where(x => !x.IsActive);
        else
            status = "All";

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Total = await _db.Services.CountAsync();
        ViewBag.Active = await _db.Services.CountAsync(x => x.IsActive);
        ViewBag.Inactive = await _db.Services.CountAsync(x => !x.IsActive);

        return View(await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync());
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.Shops = new SelectList(
            await _db.Shops.AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.ShopName)
                .ToListAsync(),
            "ShopId",
            "ShopName");

        ViewBag.Categories = new SelectList(
            await _db.ServiceCategories.AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.CategoryName)
                .ToListAsync(),
            "ServiceCategoryId",
            "CategoryName");
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View(new Service());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Service model)
    {
        model.ServiceName = model.ServiceName?.Trim() ?? "";
        model.ImageUrl = model.ImageUrl?.Trim();
        model.Unit = model.Unit?.Trim();
        model.ProcessingTime = model.ProcessingTime?.Trim();

        ModelState.Remove(nameof(model.Shop));
        ModelState.Remove(nameof(model.ServiceCategory));

        var shop = await _db.Shops.FindAsync(model.ShopId);

        if (shop == null || !shop.IsActive)
        {
            ModelState.AddModelError(
                nameof(model.ShopId),
                "Vui lòng chọn cửa hàng đang hoạt động.");
        }

        if (model.ServiceCategoryId.HasValue)
        {
            var category = await _db.ServiceCategories
                .FindAsync(model.ServiceCategoryId.Value);

            if (category == null || !category.IsActive)
            {
                ModelState.AddModelError(
                    nameof(model.ServiceCategoryId),
                    "Danh mục không hợp lệ hoặc đã ngừng hoạt động.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        model.IsActive = true;
        model.CreatedAt = DateTime.UtcNow;

        _db.Services.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Thêm dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _db.Services.FindAsync(id);

        if (service == null)
            return NotFound();

        await LoadOptionsAsync();
        return View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Service model)
    {
        if (id != model.ServiceId)
            return BadRequest();

        var service = await _db.Services.FindAsync(id);

        if (service == null)
            return NotFound();

        model.ServiceName = model.ServiceName?.Trim() ?? "";
        model.ImageUrl = model.ImageUrl?.Trim();
        model.Unit = model.Unit?.Trim();
        model.ProcessingTime = model.ProcessingTime?.Trim();

        ModelState.Remove(nameof(model.Shop));
        ModelState.Remove(nameof(model.ServiceCategory));

        var shop = await _db.Shops.FindAsync(model.ShopId);

        if (shop == null || !shop.IsActive)
        {
            ModelState.AddModelError(
                nameof(model.ShopId),
                "Vui lòng chọn cửa hàng đang hoạt động.");
        }

        if (model.ServiceCategoryId.HasValue)
        {
            var category = await _db.ServiceCategories
                .FindAsync(model.ServiceCategoryId.Value);

            if (category == null)
            {
                ModelState.AddModelError(
                    nameof(model.ServiceCategoryId),
                    "Danh mục không hợp lệ.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        service.ServiceName = model.ServiceName;
        service.Description = model.Description;
        service.Price = model.Price;
        service.ImageUrl = model.ImageUrl;
        service.Unit = model.Unit;
        service.ProcessingTime = model.ProcessingTime;
        service.ShopId = model.ShopId;
        service.ServiceCategoryId = model.ServiceCategoryId;
        service.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Cập nhật dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var service = await _db.Services.FindAsync(id);

        if (service == null)
            return NotFound();

        service.IsActive = !service.IsActive;
        service.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = service.IsActive
            ? "Đã kích hoạt dịch vụ."
            : "Đã ngừng hoạt động dịch vụ.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _db.Services
            .FirstOrDefaultAsync(x => x.ServiceId == id);

        if (service == null)
            return NotFound();

        // Không cho xóa dịch vụ đã phát sinh đơn hàng.
        var hasOrders = await _db.OrderItems
            .AnyAsync(x => x.ServiceId == id);

        if (hasOrders)
        {
            TempData["Error"] =
                "Không thể xóa dịch vụ vì đã phát sinh đơn hàng. Bạn có thể ngừng hoạt động dịch vụ này.";

            return RedirectToAction(nameof(Index));
        }

        _db.Services.Remove(service);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Xóa dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }
}
