using System.ComponentModel.DataAnnotations;

namespace Washup.Web.ViewModels;

public class CheckoutViewModel
{
    [Required]
    [RegularExpression("^[a-f0-9]{32}$")]
    public string CheckoutToken { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^0[0-9]{9}$",
        ErrorMessage = "Số điện thoại phải có 10 chữ số.")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
    [StringLength(300)]
    public string Address { get; set; } = "";

    [StringLength(500)]
    public string? Note { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime PickupDate { get; set; }
        = DateTime.UtcNow.AddHours(7).Date.AddDays(1);

    [Required(ErrorMessage = "Vui lòng chọn khung giờ.")]
    public string PickupTimeSlot { get; set; } = "";

    [StringLength(50)]
    public string? VoucherCode { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = "COD";

    public CartViewModel Cart { get; set; } = new();

    public string SelectedIds { get; set; } = "";

    public decimal ShippingFee { get; set; }

    public decimal Discount { get; set; }

    public decimal TotalAmount { get; set; }

    public List<ShopCheckoutViewModel> Shops { get; set; }
        = new();
}
