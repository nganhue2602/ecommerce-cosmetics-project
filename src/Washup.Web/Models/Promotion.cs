
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Promotion
{
    public int PromotionId { get; set; }

    [Required]
    [StringLength(150)]
    public string PromotionName { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? BannerUrl { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Voucher> Vouchers { get; set; }
        = new List<Voucher>();
}
