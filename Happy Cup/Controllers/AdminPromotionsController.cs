using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.ViewModels;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin/Promotions")]
public class AdminPromotionsController : Controller
{
    private readonly IAdminService _adminService;

    public AdminPromotionsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.ActiveMenu = "Promotions";
        var promotions = await _adminService.GetAllPromotionsAsync();
        return View("~/Views/Admin/Promotions/Index.cshtml", promotions);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        ViewBag.ActiveMenu = "Promotions";
        var dto = new PromotionEditDto
        {
            StartAt = DateTime.Today,
            EndAt = DateTime.Today.AddDays(30),
            DiscountType = "PERCENT",
            DiscountValue = 10,
            MinOrderAmount = 50000,
            IsActive = true
        };
        return View("~/Views/Admin/Promotions/Edit.cshtml", dto);
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.ActiveMenu = "Promotions";
        var promo = await _adminService.GetPromotionByIdAsync(id);
        if (promo == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }

        var dto = new PromotionEditDto
        {
            PromotionId = promo.PromotionId,
            Code = promo.Code,
            DiscountType = promo.DiscountType,
            DiscountValue = promo.DiscountValue,
            MinOrderAmount = promo.MinOrderAmount,
            MaxDiscount = promo.MaxDiscount,
            StartAt = promo.StartAt,
            EndAt = promo.EndAt,
            UsageLimit = promo.UsageLimit,
            UsedCount = promo.UsedCount,
            IsActive = promo.IsActive
        };

        return View("~/Views/Admin/Promotions/Edit.cshtml", dto);
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(PromotionEditDto dto)
    {
        if (dto.EndAt <= dto.StartAt)
        {
            ModelState.AddModelError("EndAt", "Ngày kết thúc phải sau ngày bắt đầu.");
        }

        if (dto.DiscountType == "PERCENT" && dto.DiscountValue > 100)
        {
            ModelState.AddModelError("DiscountValue", "Giảm giá phần trăm không được vượt quá 100%.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.ActiveMenu = "Promotions";
            return View("~/Views/Admin/Promotions/Edit.cshtml", dto);
        }

        var success = await _adminService.SavePromotionAsync(dto);
        if (success)
        {
            TempData["SuccessMessage"] = dto.PromotionId == 0
                ? $"Đã tạo mã giảm giá '{dto.Code}' thành công!"
                : $"Đã cập nhật mã giảm giá '{dto.Code}' thành công!";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = "Không thể lưu mã giảm giá. Vui lòng kiểm tra lại.";
        ViewBag.ActiveMenu = "Promotions";
        return View("~/Views/Admin/Promotions/Edit.cshtml", dto);
    }

    [HttpPost("Toggle/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        await _adminService.TogglePromotionStatusAsync(id);
        TempData["SuccessMessage"] = "Đã cập nhật trạng thái kích hoạt/vô hiệu hóa mã.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _adminService.DeletePromotionAsync(id);
        TempData["SuccessMessage"] = "Đã xóa mã giảm giá.";
        return RedirectToAction(nameof(Index));
    }
}
