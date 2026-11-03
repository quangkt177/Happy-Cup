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

    public AuthController(CoffeeGoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == model.Email);

        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        bool passwordValid = false;
        try
        {
            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password);
            passwordValid = result != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            passwordValid = false;
        }

        if (!passwordValid && user.PasswordHash == model.Password)
        {
            passwordValid = true;
        }

        if (!passwordValid)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.RoleName)
        };

        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (user.Role.RoleName == "ADMIN")
            return RedirectToAction("Index", "Admin");

        if (user.Role.RoleName == "STAFF")
            return RedirectToAction("Index", "Staff");

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login", "Auth");
    }
}
