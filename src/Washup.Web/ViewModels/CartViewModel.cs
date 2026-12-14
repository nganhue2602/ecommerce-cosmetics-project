namespace Washup.Web.ViewModels;

public class CartSessionItem
{
    public int ServiceId { get; set; }
    public decimal Quantity { get; set; }
    public bool Selected { get; set; } = true;
}

public class CartItemViewModel
{
    public int ServiceId { get; set; }
    public int ShopId { get; set; }
    public string ServiceName { get; set; } = "";
    public string ShopName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public decimal Quantity { get; set; }
    public bool Selected { get; set; } = true;

    public decimal TotalPrice => UnitPrice * Quantity;
}

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();

    public decimal Subtotal => Items.Sum(x => x.TotalPrice);

    public int ItemCount => Items.Count;
}
