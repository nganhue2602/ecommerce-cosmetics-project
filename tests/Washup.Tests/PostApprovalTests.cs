using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Controllers;
using Washup.Web.Data;
using Washup.Web.Models;
using Xunit;

namespace Washup.Tests;

public class PostApprovalTests
{
    [Fact]
    public async Task CoverAndPostRequireApprovalOfCurrentRevision()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE "User" (UserId INTEGER PRIMARY KEY, FullName TEXT);
            INSERT INTO "User" VALUES(4,'Test');
            """);
        PostsController Actor(int id, string role)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()), new Claim(ClaimTypes.Role, role)
            }, "test"));
            return new PostsController(db) {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } }
            };
        }
        static List<NewsPost> Rows(IActionResult result) =>
            Assert.IsType<List<NewsPost>>(Assert.IsType<ViewResult>(result).Model);
        var writer = Actor(4,"Customer");
        var other = Actor(5,"Seller");
        var admin = Actor(1,"Admin");
        var guest = Actor(0,"Guest");
        var item = new NewsPost { Title="Test", Body="Content", Published=true };
        using var stream = new MemoryStream(Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII="));
        var file = new FormFile(stream,0,stream.Length,"photo","cover.png");
        Assert.IsType<RedirectToActionResult>(await writer.Save(item,"submit",file));
        var pending = Assert.Single(Rows(await admin.Manage()));
        Assert.Equal("Pending", pending.State);
        Assert.Empty(Rows(await guest.Index()));
        Assert.IsType<NotFoundResult>(await other.Photo(item.Id,pending.Revision));
        Assert.IsType<NotFoundResult>(await other.Edit(item.Id));
        Assert.IsType<ForbidResult>(await writer.Moderate(item.Id,pending.Revision,"approve"));
        Assert.IsType<FileContentResult>(await admin.Photo(item.Id,pending.Revision));
        await writer.Save(pending,"submit",null);
        Assert.IsType<ConflictObjectResult>(await admin.Moderate(item.Id,pending.Revision,"approve"));
        var current = Assert.Single(Rows(await admin.Manage()));
        await admin.Moderate(item.Id,current.Revision,"approve");
        var published = Assert.Single(Rows(await guest.Index()));
        Assert.IsType<FileContentResult>(await guest.Photo(item.Id,published.Revision));
        await writer.Save(published,"submit",null);
        Assert.Empty(Rows(await guest.Index()));
        Assert.IsType<NotFoundResult>(await guest.Photo(item.Id,published.Revision));
        var last = Assert.Single(Rows(await admin.Manage()));
        await admin.Moderate(item.Id,last.Revision,"reject");
        Assert.Equal("Rejected", Assert.Single(Rows(await writer.Manage())).State);
        Assert.Empty(Rows(await guest.Index()));
    }
}
