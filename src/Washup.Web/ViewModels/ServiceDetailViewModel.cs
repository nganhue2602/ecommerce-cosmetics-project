using Washup.Web.Models;

namespace Washup.Web.ViewModels;

public class ServiceDetailViewModel
{
    public Service Service { get; set; } = null!;

    public List<Review> Reviews { get; set; } = new();

    public List<Service> Services { get; set; } = new();

    public CreateReviewViewModel? ReviewForm { get; set; }
}
