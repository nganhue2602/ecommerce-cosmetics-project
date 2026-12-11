using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CatalogApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("services")]
    public async Task<IActionResult> GetServices()
    {
        var services = await _db.Services
            .AsNoTracking()
            .Where(s => s.IsActive && s.Shop.IsActive)
            .Include(s => s.Shop)
            .Include(s => s.ServiceCategory)
            .OrderBy(s => s.ServiceId)
            .ToListAsync();

        var reviews = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.Status == "Approved")
            .Select(r => new
            {
                ServiceId = r.OrderItem.ServiceId,
                r.Rating
            })
            .ToListAsync();

        var result = services.Select(s =>
        {
            var ratings = reviews
                .Where(r => r.ServiceId == s.ServiceId)
                .ToList();

            return new
            {
                id = s.ServiceId,
                name = s.ServiceName,
                price = s.Price,
                description = s.Description,
imageUrl = s.ImageUrl,
unit = s.Unit,
processingTime = s.ProcessingTime,
shopId = s.ShopId,
                shopName = s.Shop.ShopName,
                categoryId = s.ServiceCategoryId,
                category = s.ServiceCategory?.CategoryName
                    ?? "Chưa phân loại",
                rating = ratings.Count > 0
                    ? (double?)Math.Round(
                        ratings.Average(r => r.Rating), 2)
                    : null,
                reviewCount = ratings.Count
            };
        });

        return Ok(result);
    }
}