using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Happy_Cup.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("Admin")]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("")]
    [HttpGet("Dashboard")]
    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
    {
        ViewBag.ActiveMenu = "Dashboard";
        var data = await _adminService.GetDashboardDataAsync(fromDate, toDate);
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        return View("~/Views/Admin/Dashboard.cshtml", data);
    }

    [HttpGet("Statistics")]
    public async Task<IActionResult> Statistics(int? year)
    {
        ViewBag.ActiveMenu = "Statistics";
        int targetYear = year ?? DateTime.Now.Year;
        ViewBag.TargetYear = targetYear;

        var monthly = await _adminService.GetMonthlyRevenueStatsAsync(targetYear);
        var daily = await _adminService.GetDailyRevenueStatsAsync(14);
        var data = await _adminService.GetDashboardDataAsync();

        ViewBag.MonthlyStats = monthly;
        ViewBag.DailyStats = daily;

        return View("~/Views/Admin/Statistics.cshtml", data);
    }
}
