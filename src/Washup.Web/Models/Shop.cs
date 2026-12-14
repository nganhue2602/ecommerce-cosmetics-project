
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Shop
{
    public int ShopId { get; set; }

    // ID người bán quản lý cửa hàng
    public int OwnerId { get; set; }

    [Required]
    [StringLength(150)]
    public string ShopName { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = "";

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }

    [Required]
    [StringLength(15)]
    public string Phone { get; set; } = "";

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(500)]
    public string? LogoUrl { get; set; }

    public TimeSpan? OpeningTime { get; set; }

    public TimeSpan? ClosingTime { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public User Owner { get; set; } = null!;
}
