using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.DTO;
using Repositories;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly CoffeeGoDbContext _context;

        public ProductService(CoffeeGoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Where(CoffeeCatalog.Categories)
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
        }

        public async Task<List<Product>> GetFeaturedProductsAsync(int count = 12)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Where(CoffeeCatalog.Products)
                .OrderByDescending(p => p.ProductId)
                .Take(count)
                .ToListAsync();
        }

        private IQueryable<Product> AvailableProducts(string? search, string? priceRange)
        {
            var query = _context.Products.Where(CoffeeCatalog.Products);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(keyword) ||
                                        (p.Description != null && p.Description.ToLower().Contains(keyword)));
            }

            query = priceRange switch
            {
                "under30" => query.Where(p => p.ProductVariants.Any(v => v.IsAvailable && v.Price < 30000)),
                "30to40" => query.Where(p => p.ProductVariants.Any(v => v.IsAvailable && v.Price >= 30000 && v.Price < 40000)),
                "from40" => query.Where(p => p.ProductVariants.Any(v => v.IsAvailable && v.Price >= 40000)),
                _ => query
            };

            return query;
        }

        public Task<int> GetProductCountAsync(string? search = null, string? priceRange = null)
        {
            return AvailableProducts(search, priceRange).CountAsync();
        }

        public async Task<List<Product>> GetProductsAsync(int? categoryId = null, string? search = null, string? sort = null, string? priceRange = null)
        {
            var query = AvailableProducts(search, priceRange)
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            switch (sort)
            {
                case "price_asc":
                    query = query.OrderBy(p => p.ProductVariants.Min(v => v.Price));
                    break;
                case "price_desc":
                    query = query.OrderByDescending(p => p.ProductVariants.Max(v => v.Price));
                    break;
                case "name_asc":
                    query = query.OrderBy(p => p.ProductName);
                    break;
                default:
                    query = query.OrderByDescending(p => p.ProductId);
                    break;
            }

            return await query.ToListAsync();
        }

        public async Task<ProductDetailViewModel?> GetProductDetailsAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants.Where(v => v.IsAvailable))
                .Include(p => p.Toppings.Where(t => t.IsAvailable))
                .Where(CoffeeCatalog.Products)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return null;
            }

            // Nếu sản phẩm chưa liên kết topping riêng qua ProductTopping, cho phép chọn các Topping phổ biến đang hoạt động
            var toppings = product.Toppings.ToList();
            if (!toppings.Any())
            {
                toppings = await _context.Toppings
                    .Where(t => t.IsAvailable)
                    .OrderBy(t => t.Price)
                    .ToListAsync();
            }

            var relatedProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Where(CoffeeCatalog.Products)
                .Where(p => p.ProductId != id && p.CategoryId == product.CategoryId)
                .Take(4)
                .ToListAsync();

            // Đánh giá được gắn với OrderItem, nên lấy các review có OrderItem thuộc sản phẩm này
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.OrderItem)
                .Where(r => r.OrderItem.ProductId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return new ProductDetailViewModel
            {
                Product = product,
                Variants = product.ProductVariants.OrderBy(v => v.Price).ToList(),
                AvailableToppings = toppings,
                RelatedProducts = relatedProducts,
                Reviews = reviews
            };
        }
    }
}
