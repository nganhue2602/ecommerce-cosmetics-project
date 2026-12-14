using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public AccountController(ApplicationDbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, bool registerAsSeller = false)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(x => x.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email),
                "Email này đã được sử dụng.");
            return View(model);
        }

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = email,
            Role = registerAsSeller ? "Seller" : "Customer",
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _hasher.HashPassword(user, model.Password);

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Không thể tạo tài khoản.");
            return View(model);
        }

        TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .SingleOrDefaultAsync(x => x.Email == email);

        if (user == null ||
            string.IsNullOrEmpty(user.PasswordHash) ||
            _hasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password)
                == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError("", "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            });

        if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("Index", "Admin");

        if (string.Equals(user.Role, "Seller", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("Index", "SellerOrders");

        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    [HttpGet]
    public IActionResult Profile()
    {
        return View();
    }
    [Authorize(Roles = "Customer")]
    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var id))
            return Challenge();

        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == id && x.IsActive);

        if (user == null) return Forbid();

        return View(new EditProfileViewModel
        {
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            DefaultAddress = user.DefaultAddress
        });
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(
        EditProfileViewModel model)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var id))
            return Challenge();

        var user = await _db.Users
            .FirstOrDefaultAsync(x => x.UserId == id && x.IsActive);

        if (user == null) return Forbid();

        if (string.IsNullOrWhiteSpace(model.FullName))
            ModelState.AddModelError(nameof(model.FullName),
                "Vui long nhap ho ten.");

        if (!ModelState.IsValid) return View(model);

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber?.Trim();
        user.DefaultAddress = model.DefaultAddress?.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        var auth = await HttpContext.AuthenticateAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        var identity = new ClaimsIdentity(
            User.Claims.Where(x => x.Type != ClaimTypes.Name),
            CookieAuthenticationDefaults.AuthenticationScheme);

        identity.AddClaim(new Claim(
            ClaimTypes.Name, user.FullName));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            auth.Properties);

        TempData["Success"] = "Cap nhat ho so thanh cong.";

        return RedirectToAction(nameof(Profile));
    }


    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    public IActionResult AdminCheck()
    {
        return View("RoleCheck", "Admin");
    }

    [Authorize(Roles = "Seller")]
    public IActionResult SellerCheck()
    {
        return View("RoleCheck", "Seller");
    }

    [Authorize(Roles = "Customer")]
    public IActionResult CustomerCheck()
    {
        return View("RoleCheck", "Customer");
    }
}
