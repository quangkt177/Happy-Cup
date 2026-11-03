using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Services;

namespace Happy_Cup.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // GET: /Product hoặc /Product/Index
        public async Task<IActionResult> Index(int? categoryId, string? search, string? sort, string? priceRange)
        {
            ViewBag.Categories = await _productService.GetCategoriesAsync();
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchKeyword = search;
            ViewBag.CurrentSort = sort;
            ViewBag.PriceRange = priceRange;

            var products = await _productService.GetProductsAsync(categoryId, search, sort, priceRange);
            ViewBag.AllProductCount = categoryId.HasValue && categoryId.Value > 0
                ? await _productService.GetProductCountAsync(search, priceRange)
                : products.Count;
            return View(products);
        }

        // GET: /Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var viewModel = await _productService.GetProductDetailsAsync(id);
            if (viewModel == null || viewModel.Product == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
