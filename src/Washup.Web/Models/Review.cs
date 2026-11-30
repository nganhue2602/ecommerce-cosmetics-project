using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Review
{
    public int ReviewId { get; set; }
    public int OrderItemId { get; set; }
    public int UserId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    public string Comment { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public OrderItem OrderItem { get; set; } = null!;
    public User User { get; set; } = null!;
}
