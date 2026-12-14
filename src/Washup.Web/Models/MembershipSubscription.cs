using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class MembershipSubscription
{
    public int MembershipSubscriptionId { get; set; }

    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public int ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    [StringLength(30)]
    public string PlanCode { get; set; } = "";

    [StringLength(100)]
    public string PlanName { get; set; } = "";

    public decimal Price { get; set; }

    public int Allowance { get; set; }

    [StringLength(20)]
    public string Unit { get; set; } = "";

    public int DurationDays { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? StartedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }
}
