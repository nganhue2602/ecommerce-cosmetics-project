using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Shop
{
    public int ShopId { get; set; }
    public int OwnerId { get; set; }
    public string ShopName { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User Owner { get; set; } = null!;
}
