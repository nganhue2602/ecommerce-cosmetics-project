using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class ReviewImage
{
    public int ReviewImageId { get; set; }
    public int ReviewId { get; set; }
    public string ImageUrl { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Review Review { get; set; } = null!;
}
