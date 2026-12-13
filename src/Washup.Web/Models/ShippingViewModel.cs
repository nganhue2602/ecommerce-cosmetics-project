
using System;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.Models
{
    public class ShippingViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[0-9]{9}$",
            ErrorMessage = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao nhận.")]
        [StringLength(300, MinimumLength = 10,
            ErrorMessage = "Địa chỉ phải có từ 10 đến 300 ký tự.")]
        public string Address { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng chọn ngày nhận đồ.")]
        [DataType(DataType.Date)]
        public DateTime? PickupDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn khung giờ nhận đồ.")]
        public string PickupTimeSlot { get; set; } = "";

        [StringLength(500)]
        public string? Note { get; set; }

        [Range(typeof(decimal), "0", "100000000",
            ErrorMessage = "Giá trị dịch vụ không hợp lệ.")]
        public decimal ServiceAmount { get; set; }

        public decimal ShippingFee { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
