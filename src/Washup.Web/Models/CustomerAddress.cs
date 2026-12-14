using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models;

public class CustomerAddress
{
    public int CustomerAddressId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, StringLength(80)]
    public string Label { get; set; } = "";

    [Required, StringLength(300)]
    public string Address { get; set; } = "";
}
