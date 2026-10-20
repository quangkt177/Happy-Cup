using System.Diagnostics;
using Happy_Cup.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories;

namespace Happy_Cup.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CoffeeGoDbContext _context;

        public HomeController(ILogger<HomeController> logger, CoffeeGoDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search)
        {
            var viewModel = new HomeIndexViewModel
            {
                SelectedCategoryId = categoryId,
                SearchKeyword = search
            };

            try
            {
                // 1. Load danh mục hoạt động
                viewModel.Categories = await _context.Categories
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryId)
                    .ToListAsync();

                // 2. Query sản phẩm kèm category và biến thể giá
                var query = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.ProductVariants)
                    .Where(p => p.IsAvailable);

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    query = query.Where(p => p.CategoryId == categoryId.Value);
                    var matchedCategory = viewModel.Categories.FirstOrDefault(c => c.CategoryId == categoryId.Value);
                    if (matchedCategory != null)
                    {
                        viewModel.SelectedCategoryName = matchedCategory.CategoryName;
                    }
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var keyword = search.Trim().ToLower();
                    query = query.Where(p => p.ProductName.ToLower().Contains(keyword) || 
                                            (p.Description != null && p.Description.ToLower().Contains(keyword)));
                }

                viewModel.Products = await query.ToListAsync();
                viewModel.TotalProductsCount = viewModel.Products.Count;

                // 3. Khuyến mãi / Vouchers
                viewModel.Promotions = await _context.Promotions
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.DiscountValue)
                    .Take(4)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi truy xuất dữ liệu từ CoffeeGoDbContext");
            }

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
