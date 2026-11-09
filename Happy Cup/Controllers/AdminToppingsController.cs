using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin/Toppings")]
public class AdminToppingsController : Controller
{
    private readonly IAdminService _adminService;

    public AdminToppingsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.ActiveMenu = "Toppings";
        var toppings = await _adminService.GetAllToppingsAsync();
        return View("~/Views/Admin/Toppings/Index.cshtml", toppings);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string toppingName, decimal price, bool isAvailable = true)
    {
        if (string.IsNullOrWhiteSpace(toppingName) || price < 0)
        {
            TempData["ErrorMessage"] = "Thông tin topping không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        var success = await _adminService.CreateToppingAsync(toppingName, price, isAvailable);
        if (success)
        {
            TempData["SuccessMessage"] = $"Đã thêm topping '{toppingName}' thành công.";
        }
        else
        {
            TempData["ErrorMessage"] = "Không thể thêm topping.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string toppingName, decimal price, bool isAvailable)
    {
        if (string.IsNullOrWhiteSpace(toppingName) || price < 0)
        {
            TempData["ErrorMessage"] = "Thông tin topping không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }

        var success = await _adminService.UpdateToppingAsync(id, toppingName, price, isAvailable);
        if (success)
        {
            TempData["SuccessMessage"] = "Cập nhật topping thành công.";
        }
        else
        {
            TempData["ErrorMessage"] = "Không thể cập nhật topping.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Toggle/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        await _adminService.ToggleToppingAvailabilityAsync(id);
        TempData["SuccessMessage"] = "Đã cập nhật trạng thái còn/hết hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _adminService.DeleteToppingAsync(id);
        TempData["SuccessMessage"] = "Đã xóa topping thành công.";
        return RedirectToAction(nameof(Index));
    }
}
