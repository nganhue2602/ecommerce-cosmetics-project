using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ServiceId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public Order Order { get; set; } = null!;
    public Service Service { get; set; } = null!;
}
