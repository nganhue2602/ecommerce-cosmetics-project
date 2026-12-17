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
    public int? AuthorId { get; set; }
    public string AuthorName { get; set; } = "";
    public string State { get; set; } = "Draft";
    public string Revision { get; set; } = "legacy";
    public bool HasPhoto { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string Label => State switch { "Pending" => "Chờ duyệt", "Approved" => "Đã đăng", "Rejected" => "Từ chối", _ => "Bản nháp" };
}
