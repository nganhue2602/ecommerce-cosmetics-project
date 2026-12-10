using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class ReviewAnalyticsController : Controller
{
    private readonly ApplicationDbContext _db;

    public ReviewAnalyticsController(
        ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(
            "~/Views/AdminReviews/Analytics.cshtml");
    }

    [HttpGet]
    public async Task<IActionResult> Data()
    {
        var services = await _db.Services
            .AsNoTracking()
            .Include(x => x.Shop)
            .OrderBy(x => x.ServiceId)
            .Select(x => new
            {
                id = x.ServiceId.ToString(),
                name = x.ServiceName,
                shopId = x.ShopId.ToString(),
                shopName = x.Shop.ShopName
            })
            .ToListAsync();

        var raw = await _db.Reviews
            .AsNoTracking()
            .Select(x => new
            {
                id = x.ReviewId,
                serviceId = x.OrderItem.ServiceId,
                shopId = x.OrderItem.Service.ShopId,
                name = x.OrderItem.Service.ServiceName,
                shopName = x.OrderItem.Service.Shop.ShopName,
                rating = x.Rating,
                status = x.Status,
                date = x.CreatedAt
            })
            .ToListAsync();

        var records = raw.Select(x => new
        {
            id = x.id.ToString(),
            serviceId = x.serviceId.ToString(),
            shopId = x.shopId.ToString(),
            x.name,
            x.shopName,
            x.rating,
            x.status,
            date = x.date.ToString("yyyy-MM-dd")
        });

        return Json(new
        {
            services,
            records
        });
    }
}
