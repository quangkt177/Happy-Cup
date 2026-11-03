using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models;
using Services.ViewModels;

namespace Services;

public interface IAdminService
{
    // Dashboard & Thống kê
    Task<AdminDashboardSummaryDto> GetDashboardDataAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<List<DailyRevenueDto>> GetDailyRevenueStatsAsync(int days = 7);
    Task<List<MonthlyRevenueDto>> GetMonthlyRevenueStatsAsync(int year);

    // Quản lý Danh mục (Categories)
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<bool> CreateCategoryAsync(string categoryName, bool isActive = true);
    Task<bool> UpdateCategoryAsync(int id, string categoryName, bool isActive);
    Task<bool> ToggleCategoryStatusAsync(int id);
    Task<bool> DeleteCategoryAsync(int id);

    // Quản lý Sản phẩm (Products & Variants & Toppings)
    Task<List<Product>> GetAllProductsAsync(int? categoryId = null, string? keyword = null);
    Task<ProductEditDto?> GetProductForEditAsync(int id);
    Task<bool> SaveProductAsync(ProductEditDto dto);
    Task<bool> ToggleProductStatusAsync(int id);
    Task<bool> DeleteProductAsync(int id);

    // Quản lý Topping
    Task<List<Topping>> GetAllToppingsAsync();
    Task<Topping?> GetToppingByIdAsync(int id);
    Task<bool> CreateToppingAsync(string toppingName, decimal price, bool isAvailable = true);
    Task<bool> UpdateToppingAsync(int id, string toppingName, decimal price, bool isAvailable);
    Task<bool> ToggleToppingAvailabilityAsync(int id);
    Task<bool> DeleteToppingAsync(int id);

    // Quản lý Khuyến mãi (Promotions)
    Task<List<Promotion>> GetAllPromotionsAsync();
    Task<Promotion?> GetPromotionByIdAsync(int id);
    Task<bool> SavePromotionAsync(PromotionEditDto dto);
    Task<bool> TogglePromotionStatusAsync(int id);
    Task<bool> DeletePromotionAsync(int id);

    // Quản lý Nhân viên & Shipper (Users & Roles)
    Task<List<User>> GetStaffAndShippersAsync(int? roleId = null, string? keyword = null);
    Task<User?> GetUserByIdAsync(int id);
    Task<List<Role>> GetAssignableRolesAsync();
    Task<(bool Success, string? ErrorMessage)> CreateUserAsync(UserEditDto dto);
    Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(UserEditDto dto);
    Task<bool> ToggleUserStatusAsync(int id);

    // Cấu hình Cửa hàng (StoreSettings)
    Task<StoreSettingsDto> GetStoreSettingsAsync();
    Task<bool> UpdateStoreSettingsAsync(StoreSettingsDto dto);
}
