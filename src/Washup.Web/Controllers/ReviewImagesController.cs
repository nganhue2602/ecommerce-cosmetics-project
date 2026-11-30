using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;

namespace Washup.Web.Controllers;

public class ReviewImagesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ReviewImagesController(
        ApplicationDbContext db,
        IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> ViewImage(int id)
    {
        var image = await _db.ReviewImages
            .AsNoTracking()
            .Include(x => x.Review)
            .FirstOrDefaultAsync(
                x => x.ReviewImageId == id);

        if (image == null)
            return NotFound();

        var owner = int.TryParse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier),
            out var userId)
            && image.Review.UserId == userId;

        if (image.Review.Status != "Approved" &&
            !owner &&
            !User.IsInRole("Admin"))
            return NotFound();

        var fileName = Path.GetFileName(image.ImageUrl);

        var path = Path.Combine(
            _env.ContentRootPath,
            "App_Data",
            "ReviewImages",
            fileName);

        if (!System.IO.File.Exists(path))
            return NotFound();

        var contentType =
            Path.GetExtension(fileName).ToLowerInvariant()
            switch
            {
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => null
            };

        if (contentType == null)
            return NotFound();

        Response.Headers["X-Content-Type-Options"] =
            "nosniff";

        Response.Headers["Cache-Control"] =
            "private, no-store";

        return PhysicalFile(path, contentType);
    }
}
