using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories;

public interface IAdminRepository
{
    // Categories
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task AddCategoryAsync(Category category);
    Task UpdateCategoryAsync(Category category);
    Task ToggleCategoryActiveAsync(int id);
    Task DeleteCategoryAsync(int id);

    // Products & Variants & Toppings
    Task<List<Product>> GetAllProductsWithDetailsAsync(int? categoryId = null, string? keyword = null);
    Task<Product?> GetProductByIdWithDetailsAsync(int id);
    Task AddProductAsync(Product product, List<ProductVariant> variants, List<int> toppingIds);
    Task UpdateProductAsync(Product product, List<ProductVariant> variants, List<int> toppingIds);
    Task ToggleProductAvailabilityAsync(int id);
    Task DeleteProductAsync(int id);

    // Toppings
    Task<List<Topping>> GetAllToppingsAsync();
    Task<Topping?> GetToppingByIdAsync(int id);
    Task AddToppingAsync(Topping topping);
    Task UpdateToppingAsync(Topping topping);
    Task ToggleToppingAvailabilityAsync(int id);
    Task DeleteToppingAsync(int id);

    // Promotions
    Task<List<Promotion>> GetAllPromotionsAsync();
    Task<Promotion?> GetPromotionByIdAsync(int id);
    Task AddPromotionAsync(Promotion promotion);
    Task UpdatePromotionAsync(Promotion promotion);
    Task TogglePromotionActiveAsync(int id);
    Task DeletePromotionAsync(int id);

    // Users & Roles
    Task<List<User>> GetStaffAndShippersAsync(int? roleId = null, string? keyword = null);
    Task<User?> GetUserByIdAsync(int id);
    Task<List<Role>> GetAssignableRolesAsync();
    Task AddUserAsync(User user);
    Task UpdateUserAsync(User user);
    Task ToggleUserActiveAsync(int id);

    // Store Settings
    Task<List<StoreSetting>> GetAllStoreSettingsAsync();
    Task<string?> GetSettingValueAsync(string key);
    Task SaveOrUpdateSettingAsync(string key, string value, string? description = null);

    // Orders for Dashboard & Statistics
    Task<List<Order>> GetAllOrdersForStatsAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<List<OrderItem>> GetCompletedOrderItemsAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<List<Order>> GetRecentOrdersAsync(int count = 10);
}
