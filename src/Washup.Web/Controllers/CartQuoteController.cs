using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Washup.Web.Data;
using Washup.Web.Services;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

[Route("api/cart/quote")]
public class CartQuoteController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly MultiShopCheckoutService _multiShop;

    public CartQuoteController(
        ApplicationDbContext db,
        MultiShopCheckoutService multiShop)
    {
        _db = db;
        _multiShop = multiShop;
    }

    [HttpGet]
    [ResponseCache(NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(
        string? code,
        CancellationToken cancellationToken)
    {
        var json = HttpContext.Session.GetString("WashupCart");

        var cart = string.IsNullOrEmpty(json)
            ? new List<CartSessionItem>()
            : JsonSerializer.Deserialize<List<CartSessionItem>>(json)
                ?? new List<CartSessionItem>();

        cart = cart.Where(x => x.Selected).ToList();

        var ids = cart.Select(x => x.ServiceId).ToList();

        var services = await _db.Services
            .AsNoTracking()
            .Include(x => x.Shop)
            .Where(x => ids.Contains(x.ServiceId)
                && x.IsActive && x.Shop.IsActive)
            .ToListAsync(cancellationToken);

        var model = new CartViewModel();

        foreach (var item in cart)
        {
            var service = services.FirstOrDefault(
                x => x.ServiceId == item.ServiceId);

            if (service == null ||
                item.Quantity < 0.01m ||
                item.Quantity > 100m)
            {
                return BadRequest(new
                {
                    message = "Dịch vụ hoặc số lượng không hợp lệ."
                });
            }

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

        var shops = await _multiShop.QuoteAsync(
            model, code, cancellationToken);

        var applied = shops.Count(x => x.VoucherApplied);

        var errors = shops
            .Where(x => !string.IsNullOrEmpty(x.VoucherMessage))
            .Select(x => x.ShopName + ": " + x.VoucherMessage)
            .ToList();

        var message = applied > 0
            ? $"Voucher áp dụng cho {applied}/{shops.Count} tiệm."
            : string.Join(" | ", errors);

        return Ok(new
        {
            subtotal = shops.Sum(x => x.Subtotal),
            shippingFee = shops.Sum(x => x.ShippingFee),
            discount = shops.Sum(x => x.Discount),
            totalAmount = shops.Sum(x => x.TotalAmount),
            voucherApplied = applied > 0,
            shopCount = shops.Count,
            checkoutSupported = shops.Count > 0,
            message,
            shops
        });
    }
}
