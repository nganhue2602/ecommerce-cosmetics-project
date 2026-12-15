using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Customer")]
public class AddressesController : Controller
{
    private readonly ApplicationDbContext _db;

    public AddressesController(ApplicationDbContext db)
    {
        _db = db;
    }

    private int CurrentId =>
        int.TryParse(User.FindFirstValue(
            ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private Task<bool> Active() =>
        _db.Users.AnyAsync(x =>
            x.UserId == CurrentId && x.IsActive);

    public async Task<IActionResult> Index()
    {
        if (!await Active()) return Forbid();

        return View(await _db.CustomerAddresses
            .AsNoTracking()
            .Where(x => x.UserId == CurrentId)
            .ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
        int id, string label, string address)
    {
        if (!await Active()) return Forbid();

        label = label?.Trim() ?? "";
        address = address?.Trim() ?? "";

        if (label.Length == 0 || label.Length > 80 ||
            address.Length == 0 || address.Length > 300)
            return BadRequest("Thong tin dia chi khong hop le.");

        CustomerAddress item;

        if (id == 0)
        {
            item = new CustomerAddress { UserId = CurrentId };
            _db.CustomerAddresses.Add(item);
        }
        else
        {
            var existing = await _db.CustomerAddresses
                .FirstOrDefaultAsync(x =>
                    x.CustomerAddressId == id &&
                    x.UserId == CurrentId);

            if (existing == null) return NotFound();
            item = existing;
        }

        item.Label = label;
        item.Address = address;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await Active()) return Forbid();

        var item = await _db.CustomerAddresses
            .FirstOrDefaultAsync(x =>
                x.CustomerAddressId == id &&
                x.UserId == CurrentId);

        if (item == null) return NotFound();

        _db.CustomerAddresses.Remove(item);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefault(int id)
    {
        if (!await Active()) return Forbid();

        var item = await _db.CustomerAddresses
            .FirstOrDefaultAsync(x =>
                x.CustomerAddressId == id &&
                x.UserId == CurrentId);

        if (item == null) return NotFound();

        var user = await _db.Users.FindAsync(CurrentId);

        if (user == null) return Forbid();

        user.DefaultAddress = item.Address;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
