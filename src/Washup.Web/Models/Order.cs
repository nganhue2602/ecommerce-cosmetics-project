using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Order
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
    public int? VoucherId { get; set; }
    public Voucher? Voucher { get; set; }
    public decimal Discount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal TotalAmount { get; set; }
    public User User { get; set; } = null!;
}
