using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Washup.Web.ViewModels;

public class CreateReviewViewModel
{
    [Range(1, int.MaxValue)]
    public int OrderItemId { get; set; }

    [Range(1, int.MaxValue)]
    public int ServiceId { get; set; }

    [Range(1, int.MaxValue)]
    public int ShopId { get; set; }

    [Range(1, 5, ErrorMessage = "Vui lòng chọn từ 1 đến 5 sao.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nhận xét.")]
    [StringLength(1000)]
    public string Comment { get; set; } = "";
    public List<IFormFile> Images { get; set; } = new();
}

