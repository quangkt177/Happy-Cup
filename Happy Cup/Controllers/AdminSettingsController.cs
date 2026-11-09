using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.ViewModels;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin/Settings")]
public class AdminSettingsController : Controller
{
    private readonly IAdminService _adminService;

    public AdminSettingsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.ActiveMenu = "Settings";
        var settings = await _adminService.GetStoreSettingsAsync();
        return View("~/Views/Admin/Settings/Index.cshtml", settings);
    }

    [HttpPost("Update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(StoreSettingsDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ActiveMenu = "Settings";
            return View("~/Views/Admin/Settings/Index.cshtml", dto);
        }

        var success = await _adminService.UpdateStoreSettingsAsync(dto);
        if (success)
        {
            TempData["SuccessMessage"] = "Đã lưu cài đặt cửa hàng thành công!";
        }
        else
        {
            TempData["ErrorMessage"] = "Không thể lưu cài đặt.";
        }

        return RedirectToAction(nameof(Index));
    }
}
