using Washup.Web.ViewModels;

namespace Washup.Web.Services;

public class MultiShopCheckoutService
{
    private readonly VoucherService _vouchers;
    private readonly ShippingService _shipping = new();

    public MultiShopCheckoutService(
        VoucherService vouchers)
    {
        _vouchers = vouchers;
    }

    public async Task<List<ShopCheckoutViewModel>> QuoteAsync(
        CartViewModel cart,
        string? code,
        CancellationToken cancellationToken = default)
    {
        var result = new List<ShopCheckoutViewModel>();

        foreach (var group in cart.Items.GroupBy(x => x.ShopId))
        {
            var shop = new ShopCheckoutViewModel
            {
                ShopId = group.Key,
                ShopName = group.First().ShopName,
                Items = group.ToList()
            };

            var fee = _shipping.CalculateShippingFee(
                shop.Subtotal);

            var quote = await _vouchers.QuoteAsync(
                code,
                shop.Subtotal,
                fee,
                cancellationToken);

            shop.ShippingFee = quote.ShippingFee;
            shop.Discount = quote.Discount;
            shop.TotalAmount = quote.TotalAmount;
            shop.VoucherApplied = quote.VoucherId.HasValue;
            shop.VoucherMessage = quote.Error;

            result.Add(shop);
        }

        return result;
    }
}
