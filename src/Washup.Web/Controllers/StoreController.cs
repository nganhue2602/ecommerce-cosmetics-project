using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

public class StoreController : Controller
{
    private readonly ApplicationDbContext _db;

    public StoreController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        var shop = await _db.Shops
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ShopId == id &&
                x.IsActive &&
                x.Owner.IsActive);

        if (shop == null) return NotFound();

        ViewBag.Services = await _db.Services
            .AsNoTracking()
            .Where(x => x.ShopId == id && x.IsActive)
            .OrderBy(x => x.ServiceName)
            .ToListAsync();

        return View(shop);
    }
}
