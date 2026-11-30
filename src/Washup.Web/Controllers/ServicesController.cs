using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

public class ServicesController : Controller
{
    private readonly ApplicationDbContext _db;

    public ServicesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int? id)
    {
        var services = await _db.Services
            .AsNoTracking()
            .Include(x => x.Shop)
            .OrderBy(x => x.ServiceId)
            .ToListAsync();

        if (services.Count == 0)
            return NotFound("Chua co du lieu dich vu.");

        var service = id.HasValue
            ? services.FirstOrDefault(x => x.ServiceId == id.Value)
            : services.First();

        if (service == null)
            return NotFound();

        var reviews = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.OrderItem)
            .ThenInclude(x => x.Order)
            .Where(x =>
                x.OrderItem.ServiceId == service.ServiceId &&
                x.Status == "Approved")
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        var reviewIds = reviews
            .Select(x => x.ReviewId)
            .ToList();

        ViewBag.PublicReviewImages = await _db.ReviewImages
            .AsNoTracking()
            .Where(x => reviewIds.Contains(x.ReviewId))
            .ToListAsync();

        var model = new ServiceDetailViewModel
        {
            Service = service,
            Reviews = reviews,
            Services = services
        };

        if (User.IsInRole("Customer") &&
            int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
        {
            var item = await _db.OrderItems
                .Where(x =>
                    x.ServiceId == service.ServiceId &&
                    x.Order.UserId == userId &&
                    x.Order.Status == "Completed" &&
                    !_db.Reviews.Any(r =>
                        r.OrderItemId == x.OrderItemId))
                .OrderBy(x => x.OrderItemId)
                .FirstOrDefaultAsync();

            if (item != null)
            {
                model.ReviewForm = new CreateReviewViewModel
                {
                    OrderItemId = item.OrderItemId,
                    ServiceId = service.ServiceId,
                    ShopId = service.ShopId
                };
            }
        }

        return View(model);
    }
}

