
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class ShippingDetail
{
    [Key]
    public int ShippingDetailId { get; set; }

    public int OrderId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [StringLength(10)]
    public string PhoneNumber { get; set; } = "";

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = "";

    public string? Note { get; set; }

    public DateTime PickupDate { get; set; }

    [Required]
    public string PickupTimeSlot { get; set; } = "";

    public decimal ServiceAmount { get; set; }

    public decimal ShippingFee { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? PickedUpAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public Order Order { get; set; } = null!;
}
