using System.ComponentModel.DataAnnotations;

namespace Washup.Web.ViewModels;

public class EditProfileViewModel
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [RegularExpression(@"^0[0-9]{9}$",
        ErrorMessage = "So dien thoai phai co 10 chu so.")]
    public string? PhoneNumber { get; set; }

    [StringLength(300)]
    public string? DefaultAddress { get; set; }
}
