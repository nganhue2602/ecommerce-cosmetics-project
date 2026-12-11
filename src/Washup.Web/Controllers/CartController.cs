using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Washup.Web.Data;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _db;
    private const string CartKey = "WashupCart";

    public CartController(ApplicationDbContext db)
    {
        _db = db;
    }

    private List<CartSessionItem> GetCart()
    {
        var json = HttpContext.Session.GetString(CartKey);

        return string.IsNullOrEmpty(json)
            ? new List<CartSessionItem>()
            : JsonSerializer.Deserialize<List<CartSessionItem>>(json)
                ?? new List<CartSessionItem>();
    }

    private void SaveCart(List<CartSessionItem> cart)
    {
        HttpContext.Session.SetString(
            CartKey,
            JsonSerializer.Serialize(cart)
        );
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cart = GetCart();
        var ids = cart.Select(x => x.ServiceId).ToList();

        var services = await _db.Services
            .AsNoTracking()
            .Include(x => x.Shop)
            .Where(x => ids.Contains(x.ServiceId)
                && x.IsActive && x.Shop.IsActive)
            .ToListAsync();

        var model = new CartViewModel();

        foreach (var item in cart)
        {
            var service = services.FirstOrDefault(
                x => x.ServiceId == item.ServiceId);

            if (service == null)
                continue;

            model.Items.Add(new CartItemViewModel
            {
                ServiceId = service.ServiceId,
                ShopId = service.ShopId,
                ServiceName = service.ServiceName,
                ShopName = service.Shop.ShopName,
                UnitPrice = service.Price,
                Quantity = item.Quantity
            });
        }

        if (model.Items.Count != cart.Count)
        {
            SaveCart(model.Items.Select(x => new CartSessionItem
            {
                ServiceId = x.ServiceId,
                Quantity = x.Quantity
            }).ToList());

            TempData["CartError"] =
                "Mot so dich vu khong con kha dung.";
        }

        return Redirect("/cart.html");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(
        int serviceId, decimal quantity = 1)
    {
        if (!ModelState.IsValid || quantity < 0.01m || quantity > 100m)
        {
            TempData["CartError"] = "So luong khong hop le.";
            return RedirectToAction(nameof(Index));
        }

        var service = await _db.Services
            .Include(x => x.Shop)
            .FirstOrDefaultAsync(x =>
                x.ServiceId == serviceId && x.IsActive && x.Shop.IsActive);

        if (service == null)
        {
            TempData["CartError"] = "Dich vu khong ton tai.";
            return RedirectToAction(nameof(Index));
        }

        var cart = GetCart();

        var item = cart.FirstOrDefault(
            x => x.ServiceId == serviceId);

        if (item == null)
        {
            cart.Add(new CartSessionItem
            {
                ServiceId = serviceId,
                Quantity = quantity
            });
        }
        else
        {
            if (item.Quantity + quantity > 100m)
            {
                TempData["CartError"] =
                    "So luong toi da la 100.";

                return RedirectToAction(nameof(Index));
            }

            item.Quantity += quantity;
        }

        SaveCart(cart);

        TempData["CartSuccess"] =
            "Da them dich vu vao gio hang.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int serviceId, decimal quantity)
    {
        if (!ModelState.IsValid || quantity < 0.01m || quantity > 100m)
        {
            TempData["CartError"] = "So luong khong hop le.";
            return RedirectToAction(nameof(Index));
        }

        var cart = GetCart();

        var item = cart.FirstOrDefault(
            x => x.ServiceId == serviceId);

        if (item != null)
        {
            item.Quantity = quantity;
            SaveCart(cart);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int serviceId)
    {
        var cart = GetCart();

        cart.RemoveAll(x => x.ServiceId == serviceId);

        SaveCart(cart);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(CartKey);

        return RedirectToAction(nameof(Index));
    }
}


