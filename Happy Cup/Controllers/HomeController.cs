using System.Diagnostics;
using Happy_Cup.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;
using Services;

namespace Happy_Cup.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CoffeeGoDbContext _context;
        private readonly IProductService _productService;

        public HomeController(ILogger<HomeController> logger, CoffeeGoDbContext context, IProductService productService)
        {
            _logger = logger;
            _context = context;
            _productService = productService;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search, string? sort, string? priceRange)
        {
            var viewModel = new HomeIndexViewModel
            {
                SelectedCategoryId = categoryId,
                SearchKeyword = search,
                Sort = sort,
                PriceRange = priceRange
            };

            try
            {
                // 1. Load danh mục hoạt động
                viewModel.Categories = await _context.Categories
                    .Where(CoffeeCatalog.Categories)
                    .OrderBy(c => c.CategoryId)
                    .ToListAsync();

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    var matchedCategory = viewModel.Categories.FirstOrDefault(c => c.CategoryId == categoryId.Value);
                    if (matchedCategory != null)
                    {
                        viewModel.SelectedCategoryName = matchedCategory.CategoryName;
                    }
                }

                viewModel.Products = await _productService.GetProductsAsync(categoryId, search, sort, priceRange);
                viewModel.TotalProductsCount = viewModel.Products.Count;

                // 3. Khuyến mãi / Vouchers
                viewModel.Promotions = await _context.Promotions
                    .Where(p => p.IsActive && p.StartAt <= DateTime.UtcNow && p.EndAt >= DateTime.UtcNow
                        && (!p.UsageLimit.HasValue || p.UsedCount < p.UsageLimit.Value))
                    .OrderByDescending(p => p.DiscountValue)
                    .Take(4)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi truy xuất dữ liệu từ CoffeeGoDbContext");
                ViewData["CatalogUnavailable"] = true;
            }

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Guide() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
