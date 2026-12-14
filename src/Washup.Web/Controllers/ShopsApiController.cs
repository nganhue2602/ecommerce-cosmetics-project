using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

[ApiController]
[Route("api/shops")]
public class ShopsApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ShopsApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetShops()
    {
        var shops = await _db.Shops
            .AsNoTracking()
            .Where(x => x.IsActive && x.Owner.IsActive)
            .OrderBy(x => x.ShopName)
            .Select(x => new
            {
                shopId = x.ShopId,
                shopName = x.ShopName,
                description = x.Description,
                address = x.Address,
                latitude = x.Latitude,
                longitude = x.Longitude,
                serviceCount = _db.Services.Count(s =>
                    s.ShopId == x.ShopId && s.IsActive)
            })
            .ToListAsync();

        return Ok(shops);
    }
}
