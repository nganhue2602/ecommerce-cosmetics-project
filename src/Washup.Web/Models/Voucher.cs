using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Washup.Web.Models;

public class Voucher
{
    public const string Percentage = "Percentage";
    public const string FixedAmount = "FixedAmount";
    public const string FreeShipping = "FreeShipping";

    [BindNever]
    public int VoucherId { get; set; }
    public int? PromotionId { get; set; }
    [BindNever]
    public Promotion? Promotion { get; set; }

    [Required, StringLength(40), RegularExpression(@"[a-zA-Z0-9_-]+")]
    public string Code { get; set; } = "";
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, StringLength(500)]
    public string Description { get; set; } = "";
    [Required, RegularExpression("Percentage|FixedAmount|FreeShipping")]
    public string DiscountType { get; set; } = FixedAmount;
    [Range(typeof(decimal), "0", "1000000000")]
    public decimal DiscountValue { get; set; }
    [Range(typeof(decimal), "0", "1000000000")]
    public decimal MinOrderAmount { get; set; }
    [Range(typeof(decimal), "1", "1000000000")]
    public decimal? MaxDiscountAmount { get; set; }
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }
    [Range(1, int.MaxValue)]
    public int UsageLimit { get; set; }
    [BindNever, ConcurrencyCheck]
    public int UsedCount { get; set; }
    public bool IsActive { get; set; } = true;
    [BindNever]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [BindNever]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
