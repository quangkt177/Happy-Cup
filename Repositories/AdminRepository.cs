using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly CoffeeGoDbContext _context;

    public AdminRepository(CoffeeGoDbContext context)
    {
        _context = context;
    }

    #region Categories
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .Include(c => c.Products)
            .OrderBy(c => c.CategoryId)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryId == id);
    }

    public async Task AddCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        var existing = await _context.Categories.FindAsync(category.CategoryId);
        if (existing != null)
        {
            existing.CategoryName = category.CategoryName;
            existing.IsActive = category.IsActive;
            await _context.SaveChangesAsync();
        }
    }

    public async Task ToggleCategoryActiveAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category != null)
        {
            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category != null)
        {
            if (category.Products.Any())
            {
                // Nếu danh mục đã có sản phẩm thì chỉ chuyển sang không kích hoạt để bảo toàn dữ liệu
                category.IsActive = false;
            }
            else
            {
                _context.Categories.Remove(category);
            }
            await _context.SaveChangesAsync();
        }
    }
    #endregion

    #region Products & Variants & Toppings
    public async Task<List<Product>> GetAllProductsWithDetailsAsync(int? categoryId = null, string? keyword = null)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.ProductVariants)
            .Include(p => p.Toppings)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var trimmed = keyword.Trim().ToLower();
            query = query.Where(p => p.ProductName.ToLower().Contains(trimmed) ||
                                     (p.Description != null && p.Description.ToLower().Contains(trimmed)));
        }

        return await query.OrderByDescending(p => p.ProductId).ToListAsync();
    }

    public async Task<Product?> GetProductByIdWithDetailsAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.ProductVariants)
            .Include(p => p.Toppings)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task AddProductAsync(Product product, List<ProductVariant> variants, List<int> toppingIds)
    {
        product.CreatedAt = DateTime.UtcNow;

        if (toppingIds.Any())
        {
            var toppings = await _context.Toppings
                .Where(t => toppingIds.Contains(t.ToppingId))
                .ToListAsync();
            foreach (var t in toppings)
            {
                product.Toppings.Add(t);
            }
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        foreach (var variant in variants)
        {
            variant.ProductId = product.ProductId;
            _context.ProductVariants.Add(variant);
        }
        await _context.SaveChangesAsync();
    }

    public async Task UpdateProductAsync(Product product, List<ProductVariant> variants, List<int> toppingIds)
    {
        var existing = await _context.Products
            .Include(p => p.ProductVariants)
            .Include(p => p.Toppings)
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (existing == null) return;

        existing.ProductName = product.ProductName;
        existing.CategoryId = product.CategoryId;
        existing.Description = product.Description;
        existing.ImageUrl = product.ImageUrl;
        existing.IsAvailable = product.IsAvailable;

        // Cập nhật Toppings
        existing.Toppings.Clear();
        if (toppingIds.Any())
        {
            var selectedToppings = await _context.Toppings
                .Where(t => toppingIds.Contains(t.ToppingId))
                .ToListAsync();
            foreach (var topping in selectedToppings)
            {
                existing.Toppings.Add(topping);
            }
        }

        // Cập nhật Variants (giá size S, M, L)
        foreach (var variant in variants)
        {
            var existingVariant = existing.ProductVariants
                .FirstOrDefault(v => v.SizeCode == variant.SizeCode);

            if (existingVariant != null)
            {
                existingVariant.Price = variant.Price;
                existingVariant.IsAvailable = variant.IsAvailable;
            }
            else
            {
                existing.ProductVariants.Add(new ProductVariant
                {
                    ProductId = existing.ProductId,
                    SizeCode = variant.SizeCode,
                    Price = variant.Price,
                    IsAvailable = variant.IsAvailable
                });
            }
        }

        // Xóa các variant không còn trong danh sách
        var validSizes = variants.Select(v => v.SizeCode).ToHashSet();
        var variantsToRemove = existing.ProductVariants
            .Where(v => !validSizes.Contains(v.SizeCode))
            .ToList();

        foreach (var v in variantsToRemove)
        {
            // Kiểm tra xem variant đã được đặt hàng chưa
            bool hasOrders = await _context.OrderItems.AnyAsync(oi => oi.VariantId == v.VariantId);
            if (!hasOrders)
            {
                _context.ProductVariants.Remove(v);
            }
            else
            {
                v.IsAvailable = false;
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task ToggleProductAvailabilityAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            product.IsAvailable = !product.IsAvailable;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.ProductVariants)
            .Include(p => p.Toppings)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product != null)
        {
            bool hasOrders = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);
            if (hasOrders)
            {
                // Nếu đã có đơn hàng thì không xóa vật lý mà chuyển sang trạng thái ngưng bán
                product.IsAvailable = false;
                foreach (var v in product.ProductVariants)
                {
                    v.IsAvailable = false;
                }
            }
            else
            {
                _context.ProductVariants.RemoveRange(product.ProductVariants);
                product.Toppings.Clear();
                _context.Products.Remove(product);
            }
            await _context.SaveChangesAsync();
        }
    }
    #endregion

    #region Toppings
    public async Task<List<Topping>> GetAllToppingsAsync()
    {
        return await _context.Toppings
            .Include(t => t.Products)
            .OrderBy(t => t.ToppingId)
            .ToListAsync();
    }

    public async Task<Topping?> GetToppingByIdAsync(int id)
    {
        return await _context.Toppings
            .Include(t => t.Products)
            .FirstOrDefaultAsync(t => t.ToppingId == id);
    }

    public async Task AddToppingAsync(Topping topping)
    {
        _context.Toppings.Add(topping);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateToppingAsync(Topping topping)
    {
        var existing = await _context.Toppings.FindAsync(topping.ToppingId);
        if (existing != null)
        {
            existing.ToppingName = topping.ToppingName;
            existing.Price = topping.Price;
            existing.IsAvailable = topping.IsAvailable;
            await _context.SaveChangesAsync();
        }
    }

    public async Task ToggleToppingAvailabilityAsync(int id)
    {
        var topping = await _context.Toppings.FindAsync(id);
        if (topping != null)
        {
            topping.IsAvailable = !topping.IsAvailable;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteToppingAsync(int id)
    {
        var topping = await _context.Toppings
            .Include(t => t.Products)
            .FirstOrDefaultAsync(t => t.ToppingId == id);

        if (topping != null)
        {
            bool hasOrders = await _context.OrderItemToppings.AnyAsync(oit => oit.ToppingId == id);
            if (hasOrders)
            {
                topping.IsAvailable = false;
            }
            else
            {
                topping.Products.Clear();
                _context.Toppings.Remove(topping);
            }
            await _context.SaveChangesAsync();
        }
    }
    #endregion

    #region Promotions
    public async Task<List<Promotion>> GetAllPromotionsAsync()
    {
        return await _context.Promotions
            .OrderByDescending(p => p.PromotionId)
            .ToListAsync();
    }

    public async Task<Promotion?> GetPromotionByIdAsync(int id)
    {
        return await _context.Promotions.FindAsync(id);
    }

    public async Task AddPromotionAsync(Promotion promotion)
    {
        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync();
    }

    public async Task UpdatePromotionAsync(Promotion promotion)
    {
        var existing = await _context.Promotions.FindAsync(promotion.PromotionId);
        if (existing != null)
        {
            existing.Code = promotion.Code.ToUpper().Trim();
            existing.DiscountType = promotion.DiscountType;
            existing.DiscountValue = promotion.DiscountValue;
            existing.MinOrderAmount = promotion.MinOrderAmount;
            existing.MaxDiscount = promotion.MaxDiscount;
            existing.StartAt = promotion.StartAt;
            existing.EndAt = promotion.EndAt;
            existing.UsageLimit = promotion.UsageLimit;
            existing.IsActive = promotion.IsActive;
            await _context.SaveChangesAsync();
        }
    }

    public async Task TogglePromotionActiveAsync(int id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion != null)
        {
            promotion.IsActive = !promotion.IsActive;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeletePromotionAsync(int id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion != null)
        {
            bool hasOrders = await _context.Orders.AnyAsync(o => o.PromotionId == id);
            if (hasOrders)
            {
                promotion.IsActive = false;
            }
            else
            {
                _context.Promotions.Remove(promotion);
            }
            await _context.SaveChangesAsync();
        }
    }
    #endregion

    #region Users & Roles
    public async Task<List<User>> GetStaffAndShippersAsync(int? roleId = null, string? keyword = null)
    {
        // Role 2 = STAFF, Role 3 = SHIPPER
        var query = _context.Users
            .Include(u => u.Role)
            .Where(u => u.RoleId == 2 || u.RoleId == 3);

        if (roleId.HasValue && roleId.Value > 0)
        {
            query = query.Where(u => u.RoleId == roleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var trimmed = keyword.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(trimmed) ||
                                     u.Email.ToLower().Contains(trimmed) ||
                                     (u.Phone != null && u.Phone.Contains(trimmed)));
        }

        return await query.OrderByDescending(u => u.UserId).ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserId == id);
    }

    public async Task<List<Role>> GetAssignableRolesAsync()
    {
        return await _context.Roles
            .Where(r => r.RoleName == "STAFF" || r.RoleName == "SHIPPER")
            .OrderBy(r => r.RoleId)
            .ToListAsync();
    }

    public async Task AddUserAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        var existing = await _context.Users.FindAsync(user.UserId);
        if (existing != null)
        {
            existing.FullName = user.FullName;
            existing.Email = user.Email;
            existing.Phone = user.Phone;
            existing.RoleId = user.RoleId;
            existing.IsActive = user.IsActive;

            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                existing.PasswordHash = user.PasswordHash;
            }

            await _context.SaveChangesAsync();
        }
    }

    public async Task ToggleUserActiveAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
        }
    }
    #endregion

    #region Store Settings
    public async Task<List<StoreSetting>> GetAllStoreSettingsAsync()
    {
        return await _context.StoreSettings.ToListAsync();
    }

    public async Task<string?> GetSettingValueAsync(string key)
    {
        var setting = await _context.StoreSettings.FindAsync(key);
        return setting?.SettingValue;
    }

    public async Task SaveOrUpdateSettingAsync(string key, string value, string? description = null)
    {
        var existing = await _context.StoreSettings.FindAsync(key);
        if (existing != null)
        {
            existing.SettingValue = value;
            if (description != null) existing.Description = description;
        }
        else
        {
            _context.StoreSettings.Add(new StoreSetting
            {
                SettingKey = key,
                SettingValue = value,
                Description = description
            });
        }
        await _context.SaveChangesAsync();
    }
    #endregion

    #region Orders for Dashboard & Statistics
    public async Task<List<Order>> GetAllOrdersForStatsAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.Orders.AsQueryable();

        if (fromDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(o => o.CreatedAt <= endOfDay);
        }

        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public async Task<List<OrderItem>> GetCompletedOrderItemsAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Product)
            .Where(oi => oi.Order.OrderStatus == "COMPLETED");

        if (fromDate.HasValue)
        {
            query = query.Where(oi => oi.Order.CreatedAt >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(oi => oi.Order.CreatedAt <= endOfDay);
        }

        return await query.ToListAsync();
    }

    public async Task<List<Order>> GetRecentOrdersAsync(int count = 10)
    {
        return await _context.Orders
            .OrderByDescending(o => o.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
    #endregion
}
