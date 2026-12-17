namespace Washup.Web.Models;

public sealed record ArticleDetails(NewsPost Article, List<NewsPost> Others);
