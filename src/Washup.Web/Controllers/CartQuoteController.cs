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
    private readonly VoucherService _vouchers;
    private readonly ShippingService _shipping = new();

    public CartQuoteController(
        ApplicationDbContext db,
        VoucherService vouchers)
    {
        _db = db;
        _vouchers = vouchers;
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

        if (cart.Count == 0)
        {
            return Ok(new
            {
                subtotal = 0m,
                shippingFee = 0m,
                discount = 0m,
                totalAmount = 0m,
                voucherApplied = false,
                message = "Giỏ hàng đang trống."
            });
        }

        var ids = cart.Select(x => x.ServiceId).ToList();

        var services = await _db.Services
            .AsNoTracking()
            .Where(x => ids.Contains(x.ServiceId)
                && x.IsActive && x.Shop.IsActive)
            .ToListAsync(cancellationToken);

        if (services.Count != ids.Distinct().Count())
        {
            return BadRequest(new
            {
                message = "Một số dịch vụ không còn khả dụng."
            });
        }

        decimal subtotal = 0;

        foreach (var item in cart)
        {
            var service = services.First(x =>
                x.ServiceId == item.ServiceId);

            subtotal += service.Price * item.Quantity;
        }

        var shopCount = services
            .Select(x => x.ShopId)
            .Distinct()
            .Count();

        if (shopCount > 1)
        {
            return BadRequest(new
            {
                message = "Vui lòng chọn dịch vụ cùng một tiệm để tính phí và voucher."
            });
        }

        var shippingFee = _shipping
            .CalculateShippingFee(subtotal);

        var quote = await _vouchers.QuoteAsync(
            code,
            subtotal,
            shippingFee,
            cancellationToken);

        return Ok(new
        {
            subtotal,
            shippingFee = quote.ShippingFee,
            discount = quote.Discount,
            totalAmount = quote.TotalAmount,
            voucherApplied = quote.VoucherId.HasValue,
            message = quote.Error ??
                (quote.VoucherId.HasValue
                    ? "Áp dụng voucher thành công."
                    : "")
        });
    }
}

