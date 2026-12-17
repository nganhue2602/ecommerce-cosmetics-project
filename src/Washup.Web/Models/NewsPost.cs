using System.ComponentModel.DataAnnotations;
namespace Washup.Web.Models;

public sealed class NewsPost
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Nhập tiêu đề."), StringLength(160)]
    public string Title { get; set; } = "";
    [Required(ErrorMessage = "Nhập nội dung."), StringLength(20000)]
    public string Body { get; set; } = "";
    public bool Published { get; set; }
}
