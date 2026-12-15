
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class User
{
    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    [Required]
    [StringLength(20)]
    public string Role { get; set; } = "Customer";

    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    [StringLength(300)]
    public string? DefaultAddress { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
