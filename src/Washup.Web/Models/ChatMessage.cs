using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class ChatMessage
{
    public int ChatMessageId { get; set; }

    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public int ShopId { get; set; }
    public Shop Shop { get; set; } = null!;

    public bool FromSeller { get; set; }

    [Required, StringLength(2000)]
    public string Content { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }
}
