using Washup.Web.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
public class ReviewController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ReviewController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(
            ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var items = await _db.OrderItems
            .Include(x => x.Order)
            .Include(x => x.Service)
            .ThenInclude(x => x.Shop)
            .Where(x => x.Order.UserId == CurrentUserId)
            .OrderByDescending(x => x.Order.OrderDate)
            .ToListAsync();

        ViewBag.ReviewedItems = await _db.Reviews
            .Where(x => x.UserId == CurrentUserId)
            .Select(x => x.OrderItemId)
            .ToListAsync();

        return View(items);
    }

    private async Task<string?> CheckEligibility(
        int orderItemId, int serviceId, int shopId)
    {
        var item = await _db.OrderItems
            .Include(x => x.Order)
            .Include(x => x.Service)
            .SingleOrDefaultAsync(
                x => x.OrderItemId == orderItemId);

        if (item == null)
            return "Chi tiết đơn hàng không tồn tại.";

        if (item.Order.UserId != CurrentUserId)
            return "Bạn không sở hữu đơn hàng này.";

        if (item.Order.Status != "Completed")
            return "Chỉ được đánh giá đơn hàng đã hoàn thành.";

        if (item.ServiceId != serviceId ||
            item.Service.ShopId != shopId)
            return "Dịch vụ hoặc cửa hàng không khớp.";

        if (await _db.Reviews.AnyAsync(
            x => x.OrderItemId == orderItemId))
            return "Dịch vụ này đã được đánh giá.";

        return null;
    }

    [HttpGet]
    public async Task<IActionResult> Create(
        int orderItemId, int serviceId, int shopId)
    {
        var error = await CheckEligibility(
            orderItemId, serviceId, shopId);

        if (error != null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(MyOrders));
        }

        return View(new CreateReviewViewModel
        {
            OrderItemId = orderItemId,
            ServiceId = serviceId,
            ShopId = shopId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateReviewViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Comment))
            ModelState.AddModelError(
                nameof(model.Comment),
                "Nội dung nhận xét không được để trống.");

        var imageError = ReviewImageStorage.Validate(model.Images);

        if (imageError != null)
            ModelState.AddModelError("Images", imageError);

        if (!ModelState.IsValid)
            return View(model);

        var error = await CheckEligibility(
            model.OrderItemId,
            model.ServiceId,
            model.ShopId);

        if (error != null)
        {
            ModelState.AddModelError("", error);
            return View(model);
        }

        var review = new Review
        {
            OrderItemId = model.OrderItemId,
            UserId = CurrentUserId,
            Rating = model.Rating,
            Comment = model.Comment.Trim(),
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        var savedFiles = new List<string>();

        var uploadFolder = Path.Combine(
            _env.ContentRootPath,
            "App_Data",
            "ReviewImages");

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        try
        {
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            if (model.Images.Count > 0)
                Directory.CreateDirectory(uploadFolder);

            foreach (var image in model.Images)
            {
                var extension =
                    ReviewImageStorage.DetectExtension(image);

                if (extension == null)
                    throw new InvalidDataException();

                var fileName =
                    Guid.NewGuid().ToString("N") + extension;

                var fullPath =
                    Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(
                    fullPath, FileMode.CreateNew))
                {
                    savedFiles.Add(fullPath);
                    await image.CopyToAsync(stream);
                }

                _db.ReviewImages.Add(new ReviewImage
                {
                    ReviewId = review.ReviewId,
                    ImageUrl = fileName,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is IOException ||
            ex is UnauthorizedAccessException)
        {
            await transaction.RollbackAsync();

            foreach (var path in savedFiles)
            {
                try
                {
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }

            ModelState.AddModelError("",
                "Không thể lưu đánh giá hoặc hình ảnh.");

            return View(model);
        }

        TempData["Success"] =
            "Gửi đánh giá thành công. Đánh giá đang chờ kiểm duyệt.";

        return RedirectToAction(nameof(MyOrders));
    }
}

