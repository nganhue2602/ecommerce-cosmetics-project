using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Services;

namespace Washup.Web.Controllers;

[Authorize]
public class LaundryImagesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public LaundryImagesController(
        ApplicationDbContext db,
        IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    private int CurrentId =>
        int.TryParse(User.FindFirstValue(
            ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private Task<bool> Active() =>
        _db.Users.AnyAsync(x =>
            x.UserId == CurrentId && x.IsActive);

    private string StoragePath => Path.Combine(
        _env.ContentRootPath,
        "App_Data", "LaundryImages");

    [Authorize(Roles = "Seller")]
    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(
        int id, string stage, IFormFile? image)
    {
        if (!await Active()) return Forbid();

        var order = await _db.Orders
            .Include(x => x.Shop)
            .FirstOrDefaultAsync(x =>
                x.OrderId == id &&
                x.Shop.OwnerId == CurrentId);

        if (order == null) return NotFound();

        var before = stage == "before" &&
                     order.Status == "PickedUp";

        var after = stage == "after" &&
                    (order.Status == "Processing" ||
                     order.Status == "Delivering");

        if (!before && !after)
            return BadRequest("Trang thai khong phu hop.");

        if (image == null)
            return BadRequest("Vui long chon anh.");

        var error = ReviewImageStorage.Validate(
            new List<IFormFile> { image });

        if (error != null) return BadRequest(error);

        var extension =
            ReviewImageStorage.DetectExtension(image);

        if (extension == null) return BadRequest();

        Directory.CreateDirectory(StoragePath);

        var fileName = Guid.NewGuid().ToString("N")
                       + extension;

        var path = Path.Combine(StoragePath, fileName);

        var oldFile = before
            ? order.BeforeWashImage
            : order.AfterWashImage;

        try
        {
            await using (var stream = new FileStream(
                path, FileMode.CreateNew))
            {
                await image.CopyToAsync(stream);
            }

            if (before)
                order.BeforeWashImage = fileName;
            else
                order.AfterWashImage = fileName;

            order.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }
        catch
        {
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            throw;
        }

        if (!string.IsNullOrWhiteSpace(oldFile))
        {
            var oldPath = Path.Combine(
                StoragePath, Path.GetFileName(oldFile));

            try
            {
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        TempData["Success"] = "Đã lưu ảnh quần áo.";

        return RedirectToAction(
            "Details", "SellerOrders", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ViewImage(
        int id, string stage)
    {
        if (!await Active()) return Forbid();

        var order = await _db.Orders
            .AsNoTracking()
            .Include(x => x.Shop)
            .FirstOrDefaultAsync(x => x.OrderId == id);

        if (order == null) return NotFound();

        var allowed =
            User.IsInRole("Admin") ||
            (User.IsInRole("Customer") &&
             order.UserId == CurrentId) ||
            (User.IsInRole("Seller") &&
             order.Shop.OwnerId == CurrentId);

        if (!allowed) return NotFound();

        var fileName = stage switch
        {
            "before" => order.BeforeWashImage,
            "after" => order.AfterWashImage,
            _ => null
        };

        if (string.IsNullOrWhiteSpace(fileName))
            return NotFound();

        var path = Path.Combine(
            StoragePath, Path.GetFileName(fileName));

        if (!System.IO.File.Exists(path))
            return NotFound();

        var contentType =
            Path.GetExtension(path).ToLowerInvariant()
            switch
            {
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => null
            };

        if (contentType == null) return NotFound();

        Response.Headers["Cache-Control"] =
            "private, no-store";

        Response.Headers["X-Content-Type-Options"] =
            "nosniff";

        return PhysicalFile(path, contentType);
    }
}
