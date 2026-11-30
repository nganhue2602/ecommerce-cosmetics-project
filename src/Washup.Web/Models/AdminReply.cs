using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class AdminReply
{
    public int AdminReplyId { get; set; }
    public int ReviewId { get; set; }
    public int AdminId { get; set; }
    public string ReplyContent { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public Review Review { get; set; } = null!;
    public User Admin { get; set; } = null!;
}
