using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.ViewModels;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin/Users")]
public class AdminUsersController : Controller
{
    private readonly IAdminService _adminService;

    public AdminUsersController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int? roleId, string? keyword)
    {
        ViewBag.ActiveMenu = "Users";
        ViewBag.SelectedRoleId = roleId;
        ViewBag.Keyword = keyword;
        ViewBag.Roles = await _adminService.GetAssignableRolesAsync();

        var users = await _adminService.GetStaffAndShippersAsync(roleId, keyword);
        return View("~/Views/Admin/Users/Index.cshtml", users);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserEditDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            TempData["ErrorMessage"] = "Vui lòng nhập mật khẩu cho tài khoản mới.";
            return RedirectToAction(nameof(Index));
        }

        var (success, errorMessage) = await _adminService.CreateUserAsync(dto);
        if (success)
        {
            TempData["SuccessMessage"] = $"Tạo tài khoản '{dto.FullName}' thành công!";
        }
        else
        {
            TempData["ErrorMessage"] = errorMessage ?? "Không thể tạo tài khoản.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserEditDto dto)
    {
        var (success, errorMessage) = await _adminService.UpdateUserAsync(dto);
        if (success)
        {
            TempData["SuccessMessage"] = $"Cập nhật tài khoản '{dto.FullName}' thành công!";
        }
        else
        {
            TempData["ErrorMessage"] = errorMessage ?? "Không thể cập nhật tài khoản.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Toggle/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        await _adminService.ToggleUserStatusAsync(id);
        TempData["SuccessMessage"] = "Đã thay đổi trạng thái kích hoạt tài khoản.";
        return RedirectToAction(nameof(Index));
    }
}
