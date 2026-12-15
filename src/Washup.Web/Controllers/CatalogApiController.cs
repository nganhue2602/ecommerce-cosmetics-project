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

        // Thong ke so luong dich vu trong don hang da hoan thanh
var completedItems = await _db.OrderItems
    .AsNoTracking()
    .Where(i => i.Order.Status == "Completed")
    .Select(i => new
    {
        i.ServiceId,
        i.Quantity
    })
    .ToListAsync();

var soldByService = completedItems
    .GroupBy(i => i.ServiceId)
    .ToDictionary(
        g => g.Key,
        g => g.Sum(i => i.Quantity)
    );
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
                reviewCount = ratings.Count,
soldCount = soldByService.TryGetValue(
    s.ServiceId, out var sold)
    ? sold
    : 0
            };
        });

                return Ok(result);
    }

    [HttpGet("promotions")]
    public async Task<IActionResult> GetPromotions()
    {
        var now = DateTime.UtcNow;

        var vouchers = await _db.Vouchers
            .AsNoTracking()
            .Where(v =>
                v.IsActive &&
                v.StartDate <= now &&
                v.EndDate >= now &&
                v.UsedCount < v.UsageLimit &&
                (v.Promotion == null ||
                    (v.Promotion.IsActive &&
                     v.Promotion.StartDate <= now &&
                     v.Promotion.EndDate >= now)))
            .OrderBy(v => v.EndDate)
            .Take(3)
            .Select(v => new
            {
                code = v.Code,
                name = v.Name,
                description = v.Description,
                discountType = v.DiscountType,
                discountValue = v.DiscountValue,
                minOrderAmount = v.MinOrderAmount,
                maxDiscountAmount = v.MaxDiscountAmount,
                endDate = v.EndDate
            })
            .ToListAsync();

        return Ok(vouchers);
    }
}
