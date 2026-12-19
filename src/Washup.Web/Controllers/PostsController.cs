using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;

namespace Washup.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PostsController(ApplicationDbContext db) : Controller
{
    private bool Admin => User.IsInRole("Admin");
    private int Viewer => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    private bool Owns(NewsPost p) => Viewer > 0 && (p.AuthorId == Viewer || (Admin && p.AuthorId == null));

    private bool CanPublishEdit(NewsPost p) =>
        Admin && Viewer > 0 && p.Published && p.State == "Approved";

    private Task EnsureTable() => db.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS NewsPosts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT NOT NULL, Body TEXT NOT NULL,
            Published INTEGER NOT NULL DEFAULT 0
        );
        CREATE TABLE IF NOT EXISTS PostReviewData (
            PostId INTEGER PRIMARY KEY REFERENCES NewsPosts(Id) ON DELETE CASCADE,
            AuthorId INTEGER, State TEXT NOT NULL CHECK(State IN ('Draft','Pending','Approved','Rejected')),
            Revision TEXT NOT NULL, Photo BLOB, Mime TEXT
        );
        """);

    private IQueryable<NewsPost> Posts() => db.Database.SqlQueryRaw<NewsPost>("""
        SELECT p.Id, p.Title, p.Body, p.Published, r.AuthorId,
          COALESCE(u.FullName,'WASHUP') AS AuthorName,
          COALESCE(r.State, CASE WHEN p.Published=1 THEN 'Approved' ELSE 'Draft' END) AS State,
          COALESCE(r.Revision,'legacy') AS Revision, (r.Photo IS NOT NULL) AS HasPhoto
        FROM NewsPosts p LEFT JOIN PostReviewData r ON r.PostId=p.Id
        LEFT JOIN "User" u ON u.UserId=r.AuthorId
        """);

    private IQueryable<NewsPost> PublicPosts() =>
        Posts().Where(p => p.Published && p.State == "Approved");

    private static async Task<List<NewsPost>> Previews(IQueryable<NewsPost> query)
    {
        var rows = await query.Select(p => new
        {
            p.Id, p.Title, p.AuthorName, p.HasPhoto, p.Revision,
            Excerpt = p.Body.Substring(0, 181)
        }).ToListAsync();
        return rows.Select(p => new NewsPost
        {
            Id = p.Id, Title = p.Title, AuthorName = p.AuthorName,
            HasPhoto = p.HasPhoto, Revision = p.Revision, Published = true, State = "Approved",
            Body = string.Concat(p.Excerpt.EnumerateRunes().Take(180).Select(r => r.ToString())).TrimEnd()
                   + (p.Excerpt.EnumerateRunes().Count() > 180 ? "…" : "")
        }).ToList();
    }

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        await EnsureTable();
        return View(await Previews(PublicPosts().OrderByDescending(p => p.Id)));
    }

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        await EnsureTable();
        var article = await PublicPosts().SingleOrDefaultAsync(p => p.Id == id);
        if (article == null) return NotFound();
        var others = await Previews(PublicPosts().Where(p => p.Id != id)
            .OrderByDescending(p => p.Id).Take(3));
        return View(new ArticleDetails(article, others));
    }

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Photo(int id, string revision)
    {
        await EnsureTable();
        var admin = Admin;
        var viewer = Viewer;
        var rows = await db.Database.SqlQuery<PhotoRow>($"""
            SELECT r.Photo AS ContentBytes, r.Mime FROM PostReviewData r
            JOIN NewsPosts p ON p.Id=r.PostId
            WHERE p.Id={id} AND r.Revision={revision} AND r.Photo IS NOT NULL
            AND ((p.Published=1 AND r.State='Approved') OR ({viewer}>0 AND r.AuthorId={viewer})
                 OR ({admin}=1 AND (r.State!='Draft' OR r.AuthorId IS NULL)))
            """).ToListAsync();
        var image = rows.FirstOrDefault();
        if (image == null) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(image.ContentBytes, image.Mime);
    }

    public sealed class PhotoRow
    {
        public byte[] ContentBytes { get; set; } = [];
        public string Mime { get; set; } = "";
    }

    [HttpGet]
    public async Task<IActionResult> Manage()
    {
        if (Viewer <= 0) return Forbid();
        await EnsureTable();
        var query = Posts();
        var uid = Viewer;
        query = Admin ? query.Where(p => p.State != "Draft" || p.AuthorId == null || p.AuthorId == uid)
                      : query.Where(p => p.AuthorId == uid);
        ViewBag.Viewer = uid;
        return View(await query.OrderByDescending(p => p.State == "Pending").ThenByDescending(p => p.Id).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id = 0)
    {
        if (id == 0) return View(new NewsPost());
        await EnsureTable();
        var post = await Posts().SingleOrDefaultAsync(p => p.Id == id);
        if (post == null || !(Owns(post) || CanPublishEdit(post))) return NotFound();
        return View(post);
    }

    [HttpPost, RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Save([Bind("Id,Title,Body,Revision")] NewsPost post,
        string intent, IFormFile? photo, bool removePhoto = false)
    {
        if (Viewer <= 0) return Forbid();
        var publishEdit = intent == "updatePublished";
        if (publishEdit && (!Admin || post.Id <= 0)) return Forbid();
        if (!publishEdit && intent != "submit" && intent != "draft") return BadRequest();
        await EnsureTable();
        byte[]? bytes = null;
        string? mime = null;
        if (photo != null)
        {
            var error = ReviewImageStorage.Validate(new List<IFormFile> { photo });
            if (error != null) ModelState.AddModelError("photo", error);
            else
            {
                mime = ReviewImageStorage.DetectExtension(photo) switch
                {
                    ".png" => "image/png", ".webp" => "image/webp", _ => "image/jpeg"
                };
                using var buffer = new MemoryStream();
                await photo.CopyToAsync(buffer);
                bytes = buffer.ToArray();
            }
        }
        await using var tx = await db.Database.BeginTransactionAsync();
        int? author = Viewer;
        if (post.Id != 0)
        {
            var old = await Posts().SingleOrDefaultAsync(p => p.Id == post.Id);
            if (old == null) return NotFound();
            if (publishEdit)
            {
                if (!CanPublishEdit(old)) return Forbid();
                author = old.AuthorId;
            }
            else if (!Owns(old)) return NotFound();
            if (post.Revision != old.Revision) return Conflict("Bài đã thay đổi. Hãy tải lại trang.");
            post.HasPhoto = old.HasPhoto;
            post.State = old.State;
            post.Published = old.Published;
            post.AuthorId = old.AuthorId;
        }
        if (!ModelState.IsValid) return View("Edit", post);
        if (post.Id == 0)
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO NewsPosts(Title,Body,Published) VALUES({post.Title.Trim()},{post.Body.Trim()},0)");
            post.Id = await db.Database.SqlQueryRaw<int>("SELECT last_insert_rowid() AS Value").SingleAsync();
        }
        else
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE NewsPosts SET Title={post.Title.Trim()}, Body={post.Body.Trim()}, Published={publishEdit} WHERE Id={post.Id}");
        var state = publishEdit ? "Approved" : intent == "submit" ? "Pending" : "Draft";
        var version = Guid.NewGuid().ToString("N");
        var keep = bytes == null && !removePhoto;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO PostReviewData(PostId,AuthorId,State,Revision,Photo,Mime)
            VALUES({post.Id},{author},{state},{version},{bytes},{mime})
            ON CONFLICT(PostId) DO UPDATE SET State=excluded.State, Revision=excluded.Revision,
                Photo=CASE WHEN {keep} THEN PostReviewData.Photo ELSE excluded.Photo END,
                Mime=CASE WHEN {keep} THEN PostReviewData.Mime ELSE excluded.Mime END
            """);
        await tx.CommitAsync();
        if (publishEdit) return RedirectToAction(nameof(Details), new { id = post.Id });
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Moderate(int id, string revision, string decision)
    {
        if (!Admin) return Forbid();
        if (decision != "approve" && decision != "reject") return BadRequest();
        await EnsureTable();
        await using var tx = await db.Database.BeginTransactionAsync();
        var approve = decision == "approve";
        var next = approve ? "Approved" : "Rejected";
        var changed = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE PostReviewData SET State={next}, Revision={Guid.NewGuid().ToString("N")}
            WHERE PostId={id} AND State='Pending' AND Revision={revision}
            """);
        if (changed != 1) return Conflict("Bài đã thay đổi. Hãy tải lại để duyệt đúng phiên bản.");
        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE NewsPosts SET Published={approve} WHERE Id={id}");
        await tx.CommitAsync();
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, string revision)
    {
        await EnsureTable();
        await using var tx = await db.Database.BeginTransactionAsync();
        var p = await Posts().SingleOrDefaultAsync(x => x.Id == id);
        if (p == null || !(Owns(p) || (Admin && p.State != "Draft"))) return NotFound();
        if (revision != p.Revision) return Conflict("Bài đã thay đổi. Hãy tải lại trang.");
        await db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM PostReviewData WHERE PostId={id}");
        await db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM NewsPosts WHERE Id={id}");
        await tx.CommitAsync();
        return RedirectToAction(nameof(Manage));
    }
}
