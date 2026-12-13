
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Voucher
{
    public int VoucherId { get; set; }

    public int? PromotionId { get; set; }

    [Required]
    [StringLength(50)]
    public string Code { get; set; } = "";

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    // Percentage, FixedAmount, FreeShipping
    [Required]
    [StringLength(30)]
    public string DiscountType { get; set; } = "Percentage";

    public decimal DiscountValue { get; set; }

    public decimal MinOrderAmount { get; set; }

    public decimal? MaxDiscountAmount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int UsageLimit { get; set; }

    public int UsedCount { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public Promotion? Promotion { get; set; }

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}
