using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class ReviewReport
{
    [Key]
    public int ReportId { get; set; }

    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public string Reason { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    public int? ProcessedBy { get; set; }

    public Review Review { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? Processor { get; set; }
}
