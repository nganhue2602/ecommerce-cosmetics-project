using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Washup.Web.Data;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

[Route("api/cart")]
public class CartApiController : Controller
{
    private readonly ApplicationDbContext _db;
    private const string CartKey = "WashupCart";

    public CartApiController(ApplicationDbContext db)
    {
        _db = db;
    }

    private List<CartSessionItem> GetCart()
    {
        var json = HttpContext.Session.GetString(CartKey);

        return string.IsNullOrEmpty(json)
            ? new List<CartSessionItem>()
            : JsonSerializer.Deserialize<List<CartSessionItem>>(json)
                ?? new List<CartSessionItem>();
    }

    private void SaveCart(List<CartSessionItem> cart)
    {
        HttpContext.Session.SetString(
            CartKey,
            JsonSerializer.Serialize(cart)
        );
    }

    private async Task<CartViewModel> BuildCart()
    {
        var cart = GetCart();
        var ids = cart.Select(x => x.ServiceId).ToList();

        var services = await _db.Services
            .AsNoTracking()
            .Include(x => x.Shop)
            .Where(x => ids.Contains(x.ServiceId)
                && x.IsActive && x.Shop.IsActive)
            .ToListAsync();

        var model = new CartViewModel();

        foreach (var item in cart)
        {
            var service = services.FirstOrDefault(
                x => x.ServiceId == item.ServiceId);

            if (service == null)
                continue;

            model.Items.Add(new CartItemViewModel
            {
                ServiceId = service.ServiceId,
                ShopId = service.ShopId,
                ServiceName = service.ServiceName,
                ShopName = service.Shop.ShopName,
                UnitPrice = service.Price,
                Quantity = item.Quantity, Selected = item.Selected
            });
        }

        return model;
    }

    [HttpGet("token")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Token(
        [FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            token = tokens.RequestToken
        });
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index()
    {
        return Ok(await BuildCart());
    }

    [HttpGet("services")]
    public async Task<IActionResult> Services()
    {
        var services = await _db.Services
            .AsNoTracking()
            .Where(x => x.IsActive && x.Shop.IsActive)
            .Select(x => new
            {
                x.ServiceId,
                x.ServiceName,
                x.ShopId,
                x.Shop.ShopName,
                x.Price,
                x.Description
            })
            .ToListAsync();

        return Ok(services);
    }

    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(
        [FromBody] CartSessionItem request)
    {
        if (request == null || !ModelState.IsValid
            || request.Quantity < 0.01m
            || request.Quantity > 100m)
        {
            return BadRequest(new
            {
                message = "Số lượng không hợp lệ."
            });
        }

        var exists = await _db.Services.AnyAsync(x =>
            x.ServiceId == request.ServiceId
            && x.IsActive && x.Shop.IsActive);

        if (!exists)
        {
            return NotFound(new
            {
                message = "Dịch vụ không còn khả dụng."
            });
        }

        var cart = GetCart();

        var item = cart.FirstOrDefault(x =>
            x.ServiceId == request.ServiceId);

        if (item == null)
        {
            cart.Add(new CartSessionItem
            {
                ServiceId = request.ServiceId,
                Quantity = request.Quantity
            });
        }
        else
        {
            if (item.Quantity + request.Quantity > 100m)
            {
                return BadRequest(new
                {
                    message = "Số lượng tối đa là 100."
                });
            }

            item.Quantity += request.Quantity;
        }

        SaveCart(cart);

        return Ok(await BuildCart());
    }

    [HttpPost("update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        [FromBody] CartSessionItem request)
    {
        if (request == null || !ModelState.IsValid
            || request.Quantity < 0.01m
            || request.Quantity > 100m)
        {
            return BadRequest(new
            {
                message = "Số lượng không hợp lệ."
            });
        }

        var cart = GetCart();

        var item = cart.FirstOrDefault(x =>
            x.ServiceId == request.ServiceId);

        if (item == null)
        {
            return NotFound(new
            {
                message = "Dịch vụ không có trong giỏ hàng."
            });
        }

        item.Quantity = request.Quantity;

        SaveCart(cart);

        return Ok(await BuildCart());
    }

    [HttpPost("remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(
        [FromBody] CartSessionItem request)
    {
        if (request == null || !ModelState.IsValid)
            return BadRequest();

        var cart = GetCart();

        cart.RemoveAll(x =>
            x.ServiceId == request.ServiceId);

        SaveCart(cart);

        return Ok(await BuildCart());
    }

    [HttpPost("select")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SelectItems(
        [FromBody] int[] selectedIds)
    {
        if (selectedIds == null || !ModelState.IsValid)
            return BadRequest();

        var cart = GetCart();
        var ids = selectedIds.ToHashSet();

        if (ids.Any(id => !cart.Any(x => x.ServiceId == id)))
            return BadRequest();

        foreach (var item in cart)
            item.Selected = ids.Contains(item.ServiceId);

        SaveCart(cart);

        return Ok(await BuildCart());
    }

    [HttpPost("clear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        HttpContext.Session.Remove(CartKey);

        return Ok(await BuildCart());
    }
}
