using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class Service
{
    public int ServiceId { get; set; }
    public int ShopId { get; set; }
    public string ServiceName { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Shop Shop { get; set; } = null!;
}
