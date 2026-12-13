
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Service
{
    public int ServiceId { get; set; }

    // Cửa hàng cung cấp dịch vụ
    [Required]
    public int ShopId { get; set; }

    public Shop Shop { get; set; } = null!;

    // Danh mục dịch vụ
    public int? ServiceCategoryId { get; set; }

    public ServiceCategory? ServiceCategory { get; set; }

    // Thông tin dịch vụ
    [Required(ErrorMessage = "Vui lòng nhập tên dịch vụ.")]
    [StringLength(150, ErrorMessage = "Tên dịch vụ không được vượt quá 150 ký tự.")]
    public string ServiceName { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự.")]
    public string Description { get; set; } = "";

    // Thông tin hiển thị dịch vụ
    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [StringLength(30)]
    public string? Unit { get; set; }

    [StringLength(100)]
    public string? ProcessingTime { get; set; }

    [Range(0.01, 100000000, ErrorMessage = "Giá dịch vụ phải lớn hơn 0.")]
    public decimal Price { get; set; }

    // Trạng thái và thời gian
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
