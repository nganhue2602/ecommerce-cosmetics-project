using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Washup.Web.Models;

public class Promotion
{
    [BindNever]
    public int PromotionId { get; set; }
    [Required, StringLength(100)]
    public string PromotionName { get; set; } = "";
    [Required, StringLength(500)]
    public string Description { get; set; } = "";
    [StringLength(500), RegularExpression(@"https?://[^\s]+", ErrorMessage = "Nhập đường dẫn HTTP hoặc HTTPS.")]
    public string? BannerUrl { get; set; }
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    [BindNever]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [BindNever]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
