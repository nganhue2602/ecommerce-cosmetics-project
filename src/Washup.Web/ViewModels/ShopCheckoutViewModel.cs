namespace Washup.Web.ViewModels;

public class ShopCheckoutViewModel
{
    public int ShopId { get; set; }

    public string ShopName { get; set; } = "";

    public List<CartItemViewModel> Items { get; set; } = new();

    public decimal Subtotal =>
        Items.Sum(x => x.TotalPrice);

    public decimal ShippingFee { get; set; }

    public decimal Discount { get; set; }

    public decimal TotalAmount { get; set; }

    public bool VoucherApplied { get; set; }

    public string? VoucherMessage { get; set; }
}
