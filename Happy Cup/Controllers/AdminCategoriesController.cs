using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin/Categories")]
public class AdminCategoriesController : Controller
{
    private readonly IAdminService _adminService;

    public AdminCategoriesController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.ActiveMenu = "Categories";
        var categories = await _adminService.GetAllCategoriesAsync();
        return View("~/Views/Admin/Categories/Index.cshtml", categories);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string categoryName, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            TempData["ErrorMessage"] = "Tên danh mục không được để trống.";
            return RedirectToAction(nameof(Index));
        }

        var success = await _adminService.CreateCategoryAsync(categoryName, isActive);
        if (success)
        {
            TempData["SuccessMessage"] = $"Đã thêm danh mục '{categoryName}' thành công.";
        }
        else
        {
            TempData["ErrorMessage"] = "Không thể thêm danh mục.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string categoryName, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            TempData["ErrorMessage"] = "Tên danh mục không được để trống.";
            return RedirectToAction(nameof(Index));
        }

        var success = await _adminService.UpdateCategoryAsync(id, categoryName, isActive);
        if (success)
        {
            TempData["SuccessMessage"] = "Cập nhật danh mục thành công.";
        }
        else
        {
            TempData["ErrorMessage"] = "Không thể cập nhật danh mục.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Toggle/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        await _adminService.ToggleCategoryStatusAsync(id);
        TempData["SuccessMessage"] = "Thay đổi trạng thái danh mục thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _adminService.DeleteCategoryAsync(id);
        TempData["SuccessMessage"] = "Đã xử lý xóa/vô hiệu danh mục.";
        return RedirectToAction(nameof(Index));
    }
}
