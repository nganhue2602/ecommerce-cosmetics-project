
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public int ShopId { get; set; }

    public int? VoucherId { get; set; }

    [StringLength(32)]
    public string? CheckoutToken { get; set; }

    public decimal Subtotal { get; set; }

    public decimal ShippingFee { get; set; }

    public decimal Discount { get; set; }

    public decimal TotalAmount { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    [StringLength(500)]
    public string? CancelReason { get; set; }

    [StringLength(1000)]
    public string? BeforeWashCondition { get; set; }

    [StringLength(1000)]
    public string? AfterWashCondition { get; set; }

    [StringLength(100)]
    public string? BeforeWashImage { get; set; }

    [StringLength(100)]
    public string? AfterWashImage { get; set; }

    public User User { get; set; } = null!;

    public Shop Shop { get; set; } = null!;

    public Voucher? Voucher { get; set; }

    public ShippingDetail? ShippingDetail { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    public ICollection<Payment> Payments { get; set; }
        = new List<Payment>();
}
