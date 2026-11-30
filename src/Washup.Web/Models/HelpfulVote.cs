using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class HelpfulVote
{
    public int HelpfulVoteId { get; set; }
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Review Review { get; set; } = null!;
    public User User { get; set; } = null!;
}
