
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminServiceCategoriesController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminServiceCategoriesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Danh sách danh mục
    [HttpGet]
    public async Task<IActionResult> Index(string? search = null, string status = "All")
    {
        var query = _db.ServiceCategories
            .Include(x => x.Services)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x => x.CategoryName.Contains(search));
        }

        if (status == "Active")
            query = query.Where(x => x.IsActive);
        else if (status == "Inactive")
            query = query.Where(x => !x.IsActive);
        else
            status = "All";

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Total = await _db.ServiceCategories.CountAsync();
        ViewBag.Active = await _db.ServiceCategories.CountAsync(x => x.IsActive);
        ViewBag.Inactive = await _db.ServiceCategories.CountAsync(x => !x.IsActive);

        var categories = await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(categories);
    }

    // Form thêm danh mục
    [HttpGet]
    public IActionResult Create()
    {
        return View(new ServiceCategory());
    }

    // Lưu danh mục mới
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceCategory model)
    {
        model.CategoryName = model.CategoryName?.Trim() ?? "";

        if (await _db.ServiceCategories.AnyAsync(
            x => x.CategoryName.ToLower() == model.CategoryName.ToLower()))
        {
            ModelState.AddModelError(
                nameof(model.CategoryName),
                "Tên danh mục đã tồn tại.");
        }

        if (!ModelState.IsValid)
            return View(model);

        model.IsActive = true;
        model.CreatedAt = DateTime.UtcNow;

        _db.ServiceCategories.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Thêm danh mục dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }

    // Form chỉnh sửa
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.ServiceCategories.FindAsync(id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    // Lưu chỉnh sửa
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ServiceCategory model)
    {
        if (id != model.ServiceCategoryId)
            return BadRequest();

        var category = await _db.ServiceCategories.FindAsync(id);

        if (category == null)
            return NotFound();

        model.CategoryName = model.CategoryName?.Trim() ?? "";

        if (await _db.ServiceCategories.AnyAsync(
            x => x.ServiceCategoryId != id &&
                 x.CategoryName.ToLower() == model.CategoryName.ToLower()))
        {
            ModelState.AddModelError(
                nameof(model.CategoryName),
                "Tên danh mục đã tồn tại.");
        }

        if (!ModelState.IsValid)
            return View(model);

        category.CategoryName = model.CategoryName;
        category.Description = model.Description;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Cập nhật danh mục dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }

    // Kích hoạt / ngừng hoạt động danh mục
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var category = await _db.ServiceCategories.FindAsync(id);

        if (category == null)
            return NotFound();

        category.IsActive = !category.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        TempData["Success"] = category.IsActive
            ? "Đã kích hoạt danh mục."
            : "Đã ngừng hoạt động danh mục.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.ServiceCategories
        .Include(x => x.Services)
        .FirstOrDefaultAsync(x => x.ServiceCategoryId == id);

        if (category == null)
        return NotFound();

        if (category.Services.Any())
        {
        TempData["Error"] =
            "Không thể xóa danh mục vì vẫn còn dịch vụ đang liên kết. Bạn hãy ngừng hoạt động danh mục thay thế.";
        return RedirectToAction(nameof(Index));
        }

        _db.ServiceCategories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Xóa danh mục dịch vụ thành công.";
        return RedirectToAction(nameof(Index));
    }
}
