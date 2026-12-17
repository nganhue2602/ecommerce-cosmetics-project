using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public sealed class PostsController(ApplicationDbContext db) : Controller
{
    private Task EnsureTable() => db.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS NewsPosts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT NOT NULL, Body TEXT NOT NULL,
            Published INTEGER NOT NULL DEFAULT 0
        )
        """);

    private IQueryable<NewsPost> Posts() => db.Database.SqlQueryRaw<NewsPost>(
        "SELECT Id, Title, Body, Published FROM NewsPosts");

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        await EnsureTable();
        return View(await Posts().Where(p => p.Published).OrderByDescending(p => p.Id).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Manage()
    {
        await EnsureTable();
        return View(await Posts().OrderByDescending(p => p.Id).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id = 0)
    {
        if (id == 0) return View(new NewsPost());
        await EnsureTable();
        var post = await Posts().SingleOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        return View(post);
    }

    [HttpPost]
    public async Task<IActionResult> Save(NewsPost post)
    {
        if (!ModelState.IsValid) return View("Edit", post);
        await EnsureTable();
        if (post.Id == 0)
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO NewsPosts(Title,Body,Published) VALUES({post.Title.Trim()},{post.Body.Trim()},{post.Published})");
        else if (await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE NewsPosts SET Title={post.Title.Trim()}, Body={post.Body.Trim()}, Published={post.Published} WHERE Id={post.Id}") == 0)
            return NotFound();
        return RedirectToAction(nameof(Manage));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await EnsureTable();
        await db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM NewsPosts WHERE Id={id}");
        return RedirectToAction(nameof(Manage));
    }
}
