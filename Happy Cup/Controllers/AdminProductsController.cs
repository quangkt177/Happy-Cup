using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.ViewModels;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin/Products")]
public class AdminProductsController : Controller
{
    private readonly IAdminService _adminService;

    public AdminProductsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int? categoryId, string? keyword)
    {
        ViewBag.ActiveMenu = "Products";
        ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.Keyword = keyword;

        var products = await _adminService.GetAllProductsAsync(categoryId, keyword);
        return View("~/Views/Admin/Products/Index.cshtml", products);
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.ActiveMenu = "Products";
        ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
        ViewBag.AllToppings = await _adminService.GetAllToppingsAsync();

        var dto = new ProductEditDto
        {
            HasSizeM = true,
            PriceM = 30000,
            HasSizeL = true,
            PriceL = 36000
        };
        return View("~/Views/Admin/Products/Edit.cshtml", dto);
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.ActiveMenu = "Products";
        var dto = await _adminService.GetProductForEditAsync(id);
        if (dto == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
        ViewBag.AllToppings = await _adminService.GetAllToppingsAsync();
        return View("~/Views/Admin/Products/Edit.cshtml", dto);
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ProductEditDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ActiveMenu = "Products";
            ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
            ViewBag.AllToppings = await _adminService.GetAllToppingsAsync();
            return View("~/Views/Admin/Products/Edit.cshtml", dto);
        }

        await _adminService.SaveProductAsync(dto);
        TempData["SuccessMessage"] = dto.ProductId == 0
            ? $"Đã tạo mới sản phẩm '{dto.ProductName}' thành công!"
            : $"Đã cập nhật sản phẩm '{dto.ProductName}' thành công!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Toggle/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        await _adminService.ToggleProductStatusAsync(id);
        TempData["SuccessMessage"] = "Thay đổi trạng thái kinh doanh thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _adminService.DeleteProductAsync(id);
        TempData["SuccessMessage"] = "Đã xử lý xóa/ngưng kinh doanh sản phẩm.";
        return RedirectToAction(nameof(Index));
    }
}
