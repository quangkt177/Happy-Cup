using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;
using Services.ViewModels;
using System.Security.Claims;

namespace Happy_Cup.Controllers;

public class AuthController : Controller
{
    private readonly CoffeeGoDbContext _context;
    private readonly PasswordHasher<User> _hasher;

    public AuthController(CoffeeGoDbContext context)
    {
        _context = context;
        _hasher = new PasswordHasher<User>();
    }

    // GET: Register
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new RegisterViewModel());
    }

    // POST: Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string email = model.Email.Trim().ToLower();

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email.ToLower() == email);

        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email đã được sử dụng.");
            return View(model);
        }

        string? phone = string.IsNullOrWhiteSpace(model.Phone)
            ? null
            : model.Phone.Trim();

        if (phone != null)
        {
            var phoneExists = await _context.Users
                .AnyAsync(u => u.Phone == phone);

            if (phoneExists)
            {
                ModelState.AddModelError("Phone", "Số điện thoại đã được sử dụng.");
                return View(model);
            }
        }

        var customerRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.RoleName == "CUSTOMER");

        if (customerRole == null)
        {
            ModelState.AddModelError("", "Chưa cấu hình quyền CUSTOMER.");
            return View(model);
        }

        var user = new User
        {
            FullName = model.FullName.Trim(),
            Email = email,
            Phone = phone,
            RoleId = customerRole.RoleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _hasher.HashPassword(
            user, model.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";

        return RedirectToAction("Login");
    }

    // GET: Login
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel());
    }

    // POST: Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model, string? returnUrl)
    {
        if (!ModelState.IsValid)
            return View(model);

        string email = model.Email.Trim().ToLower();

        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        // Check password
        bool passwordValid = false;

        PasswordVerificationResult result =
            PasswordVerificationResult.Failed;

        try
        {
            result = _hasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password);

            passwordValid =
                result != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            passwordValid = false;
        }

        // Support old plain-text passwords
        if (!passwordValid && user.PasswordHash == model.Password)
        {
            passwordValid = true;

            // Convert old password to hash
            user.PasswordHash = _hasher.HashPassword(
                user, model.Password);

            await _context.SaveChangesAsync();
        }

        if (!passwordValid)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        // Update password hash when rehash is required
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(
                user, model.Password);

            await _context.SaveChangesAsync();
        }

        // Create user claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.RoleName)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        // Redirect to local return URL
        if (!string.IsNullOrEmpty(returnUrl) &&
            Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        // Redirect based on role
        switch (user.Role.RoleName)
        {
            case "ADMIN":
                return RedirectToAction("Index", "Admin");

            case "STAFF":
                return RedirectToAction("Index", "Staff");

            case "SHIPPER":
                return RedirectToAction("Index", "Shipper");

            case "CUSTOMER":
                return RedirectToAction("Index", "Home");

            default:
                return RedirectToAction("Index", "Home");
        }
    }

    // POST: Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login", "Auth");
    }
}
