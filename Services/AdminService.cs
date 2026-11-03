using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Models;
using Repositories;
using Services.ViewModels;

namespace Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _repo;
    private readonly PasswordHasher<User> _passwordHasher;

    public AdminService(IAdminRepository repo)
    {
        _repo = repo;
        _passwordHasher = new PasswordHasher<User>();
    }

    #region Dashboard & Thống kê
    public async Task<AdminDashboardSummaryDto> GetDashboardDataAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var orders = await _repo.GetAllOrdersForStatsAsync(fromDate, toDate);
        var orderItems = await _repo.GetCompletedOrderItemsAsync(fromDate, toDate);
        var products = await _repo.GetAllProductsWithDetailsAsync();
        var promotions = await _repo.GetAllPromotionsAsync();
        var staffUsers = await _repo.GetStaffAndShippersAsync();
        var recentOrders = await _repo.GetRecentOrdersAsync(10);

        var completedOrders = orders.Where(o => o.OrderStatus == "COMPLETED").ToList();
        decimal totalRevenue = completedOrders.Sum(o => o.TotalAmount ?? (o.Subtotal - o.DiscountAmount + o.DeliveryFee));

        // Top 5 sản phẩm bán chạy nhất
        var topProducts = orderItems
            .GroupBy(oi => new { oi.ProductId, oi.ProductName })
            .Select(g => new TopProductDto
            {
                ProductId = g.Key.ProductId ?? 0,
                ProductName = g.Key.ProductName,
                CategoryName = g.FirstOrDefault()?.Product?.Category?.CategoryName ?? "Chung",
                ImageUrl = g.FirstOrDefault()?.Product?.ImageUrl,
                TotalSold = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.UnitPrice * x.Quantity)
            })
            .OrderByDescending(x => x.TotalSold)
            .Take(5)
            .ToList();

        // Thống kê theo trạng thái
        var statusStats = orders
            .GroupBy(o => o.OrderStatus)
            .Select(g => new OrderStatusStatDto
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToList();

        // 7 ngày gần nhất
        var dailyRevenues = new List<DailyRevenueDto>();
        for (int i = 6; i >= 0; i--)
        {
            var day = DateTime.Today.AddDays(-i);
            var dayOrders = completedOrders.Where(o => o.CreatedAt.Date == day.Date).ToList();
            dailyRevenues.Add(new DailyRevenueDto
            {
                Date = day,
                DateLabel = day.ToString("dd/MM"),
                Revenue = dayOrders.Sum(o => o.TotalAmount ?? (o.Subtotal - o.DiscountAmount + o.DeliveryFee)),
                OrderCount = dayOrders.Count
            });
        }

        // 12 tháng của năm hiện tại
        int currentYear = DateTime.Now.Year;
        var monthlyRevenues = new List<MonthlyRevenueDto>();
        for (int m = 1; m <= 12; m++)
        {
            var mOrders = completedOrders
                .Where(o => o.CreatedAt.Year == currentYear && o.CreatedAt.Month == m)
                .ToList();

            monthlyRevenues.Add(new MonthlyRevenueDto
            {
                Year = currentYear,
                Month = m,
                MonthLabel = $"Thg {m}",
                Revenue = mOrders.Sum(o => o.TotalAmount ?? (o.Subtotal - o.DiscountAmount + o.DeliveryFee)),
                OrderCount = mOrders.Count
            });
        }

        return new AdminDashboardSummaryDto
        {
            TotalOrders = orders.Count,
            TotalRevenue = totalRevenue,
            CompletedOrders = completedOrders.Count,
            PendingOrders = orders.Count(o => o.OrderStatus == "PENDING" || o.OrderStatus == "CONFIRMED" || o.OrderStatus == "PREPARING"),
            DeliveringOrders = orders.Count(o => o.OrderStatus == "DELIVERING" || o.OrderStatus == "READY_FOR_DELIVERY" || o.OrderStatus == "ASSIGNED"),
            CancelledOrders = orders.Count(o => o.OrderStatus == "CANCELLED" || o.OrderStatus == "REJECTED" || o.OrderStatus == "DELIVERY_FAILED"),
            TotalProducts = products.Count,
            ActivePromotions = promotions.Count(p => p.IsActive && p.EndAt >= DateTime.UtcNow),
            TotalStaffAndShippers = staffUsers.Count,
            TopSellingProducts = topProducts,
            DailyRevenues = dailyRevenues,
            MonthlyRevenues = monthlyRevenues,
            StatusStats = statusStats,
            RecentOrders = recentOrders.Select(o => new RecentOrderDto
            {
                OrderId = o.OrderId,
                OrderCode = o.OrderCode,
                CustomerName = o.CustomerName,
                CustomerPhone = o.CustomerPhone,
                OrderType = o.OrderType,
                OrderStatus = o.OrderStatus,
                TotalAmount = o.TotalAmount ?? (o.Subtotal - o.DiscountAmount + o.DeliveryFee),
                CreatedAt = o.CreatedAt,
                PaymentMethod = o.PaymentMethod,
                PaymentStatus = o.PaymentStatus
            }).ToList()
        };
    }

    public async Task<List<DailyRevenueDto>> GetDailyRevenueStatsAsync(int days = 7)
    {
        var orders = await _repo.GetAllOrdersForStatsAsync(DateTime.Today.AddDays(-days));
        var completedOrders = orders.Where(o => o.OrderStatus == "COMPLETED").ToList();

        var result = new List<DailyRevenueDto>();
        for (int i = days - 1; i >= 0; i--)
        {
            var day = DateTime.Today.AddDays(-i);
            var dayOrders = completedOrders.Where(o => o.CreatedAt.Date == day.Date).ToList();
            result.Add(new DailyRevenueDto
            {
                Date = day,
                DateLabel = day.ToString("dd/MM"),
                Revenue = dayOrders.Sum(o => o.TotalAmount ?? (o.Subtotal - o.DiscountAmount + o.DeliveryFee)),
                OrderCount = dayOrders.Count
            });
        }
        return result;
    }

    public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueStatsAsync(int year)
    {
        var orders = await _repo.GetAllOrdersForStatsAsync(new DateTime(year, 1, 1), new DateTime(year, 12, 31, 23, 59, 59));
        var completedOrders = orders.Where(o => o.OrderStatus == "COMPLETED").ToList();

        var result = new List<MonthlyRevenueDto>();
        for (int m = 1; m <= 12; m++)
        {
            var mOrders = completedOrders.Where(o => o.CreatedAt.Month == m).ToList();
            result.Add(new MonthlyRevenueDto
            {
                Year = year,
                Month = m,
                MonthLabel = $"Tháng {m}",
                Revenue = mOrders.Sum(o => o.TotalAmount ?? (o.Subtotal - o.DiscountAmount + o.DeliveryFee)),
                OrderCount = mOrders.Count
            });
        }
        return result;
    }
    #endregion

    #region Danh mục (Categories)
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _repo.GetAllCategoriesAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _repo.GetCategoryByIdAsync(id);
    }

    public async Task<bool> CreateCategoryAsync(string categoryName, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(categoryName)) return false;

        var category = new Category
        {
            CategoryName = categoryName.Trim(),
            IsActive = isActive
        };
        await _repo.AddCategoryAsync(category);
        return true;
    }

    public async Task<bool> UpdateCategoryAsync(int id, string categoryName, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(categoryName)) return false;

        var category = new Category
        {
            CategoryId = id,
            CategoryName = categoryName.Trim(),
            IsActive = isActive
        };
        await _repo.UpdateCategoryAsync(category);
        return true;
    }

    public async Task<bool> ToggleCategoryStatusAsync(int id)
    {
        await _repo.ToggleCategoryActiveAsync(id);
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        await _repo.DeleteCategoryAsync(id);
        return true;
    }
    #endregion

    #region Sản phẩm & Size & Topping
    public async Task<List<Product>> GetAllProductsAsync(int? categoryId = null, string? keyword = null)
    {
        return await _repo.GetAllProductsWithDetailsAsync(categoryId, keyword);
    }

    public async Task<ProductEditDto?> GetProductForEditAsync(int id)
    {
        var product = await _repo.GetProductByIdWithDetailsAsync(id);
        if (product == null) return null;

        var variantS = product.ProductVariants.FirstOrDefault(v => v.SizeCode == "S");
        var variantM = product.ProductVariants.FirstOrDefault(v => v.SizeCode == "M");
        var variantL = product.ProductVariants.FirstOrDefault(v => v.SizeCode == "L");

        return new ProductEditDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            CategoryId = product.CategoryId,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            IsAvailable = product.IsAvailable,
            HasSizeS = variantS != null,
            PriceS = variantS?.Price,
            HasSizeM = variantM != null,
            PriceM = variantM?.Price,
            HasSizeL = variantL != null,
            PriceL = variantL?.Price,
            SelectedToppingIds = product.Toppings.Select(t => t.ToppingId).ToList()
        };
    }

    public async Task<bool> SaveProductAsync(ProductEditDto dto)
    {
        var product = new Product
        {
            ProductId = dto.ProductId,
            ProductName = dto.ProductName.Trim(),
            CategoryId = dto.CategoryId,
            Description = dto.Description?.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim(),
            IsAvailable = dto.IsAvailable
        };

        var variants = new List<ProductVariant>();
        if (dto.HasSizeS && dto.PriceS.HasValue)
        {
            variants.Add(new ProductVariant { SizeCode = "S", Price = dto.PriceS.Value, IsAvailable = dto.IsAvailable });
        }
        if (dto.HasSizeM && dto.PriceM.HasValue)
        {
            variants.Add(new ProductVariant { SizeCode = "M", Price = dto.PriceM.Value, IsAvailable = dto.IsAvailable });
        }
        if (dto.HasSizeL && dto.PriceL.HasValue)
        {
            variants.Add(new ProductVariant { SizeCode = "L", Price = dto.PriceL.Value, IsAvailable = dto.IsAvailable });
        }

        // Nếu người dùng không chọn size nào thì mặc định tạo size M giá 0
        if (!variants.Any())
        {
            variants.Add(new ProductVariant { SizeCode = "M", Price = dto.PriceM ?? 0, IsAvailable = dto.IsAvailable });
        }

        if (dto.ProductId == 0)
        {
            await _repo.AddProductAsync(product, variants, dto.SelectedToppingIds ?? new List<int>());
        }
        else
        {
            await _repo.UpdateProductAsync(product, variants, dto.SelectedToppingIds ?? new List<int>());
        }

        return true;
    }

    public async Task<bool> ToggleProductStatusAsync(int id)
    {
        await _repo.ToggleProductAvailabilityAsync(id);
        return true;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        await _repo.DeleteProductAsync(id);
        return true;
    }
    #endregion

    #region Toppings
    public async Task<List<Topping>> GetAllToppingsAsync()
    {
        return await _repo.GetAllToppingsAsync();
    }

    public async Task<Topping?> GetToppingByIdAsync(int id)
    {
        return await _repo.GetToppingByIdAsync(id);
    }

    public async Task<bool> CreateToppingAsync(string toppingName, decimal price, bool isAvailable = true)
    {
        if (string.IsNullOrWhiteSpace(toppingName)) return false;

        var topping = new Topping
        {
            ToppingName = toppingName.Trim(),
            Price = price,
            IsAvailable = isAvailable
        };
        await _repo.AddToppingAsync(topping);
        return true;
    }

    public async Task<bool> UpdateToppingAsync(int id, string toppingName, decimal price, bool isAvailable)
    {
        if (string.IsNullOrWhiteSpace(toppingName)) return false;

        var topping = new Topping
        {
            ToppingId = id,
            ToppingName = toppingName.Trim(),
            Price = price,
            IsAvailable = isAvailable
        };
        await _repo.UpdateToppingAsync(topping);
        return true;
    }

    public async Task<bool> ToggleToppingAvailabilityAsync(int id)
    {
        await _repo.ToggleToppingAvailabilityAsync(id);
        return true;
    }

    public async Task<bool> DeleteToppingAsync(int id)
    {
        await _repo.DeleteToppingAsync(id);
        return true;
    }
    #endregion

    #region Khuyến mãi (Promotions)
    public async Task<List<Promotion>> GetAllPromotionsAsync()
    {
        return await _repo.GetAllPromotionsAsync();
    }

    public async Task<Promotion?> GetPromotionByIdAsync(int id)
    {
        return await _repo.GetPromotionByIdAsync(id);
    }

    public async Task<bool> SavePromotionAsync(PromotionEditDto dto)
    {
        if (dto.EndAt <= dto.StartAt) return false;
        if (dto.DiscountType == "PERCENT" && dto.DiscountValue > 100) return false;

        var promotion = new Promotion
        {
            PromotionId = dto.PromotionId,
            Code = dto.Code.Trim().ToUpper(),
            DiscountType = dto.DiscountType,
            DiscountValue = dto.DiscountValue,
            MinOrderAmount = dto.MinOrderAmount,
            MaxDiscount = dto.MaxDiscount,
            StartAt = dto.StartAt,
            EndAt = dto.EndAt,
            UsageLimit = dto.UsageLimit,
            UsedCount = dto.UsedCount,
            IsActive = dto.IsActive
        };

        if (dto.PromotionId == 0)
        {
            await _repo.AddPromotionAsync(promotion);
        }
        else
        {
            await _repo.UpdatePromotionAsync(promotion);
        }
        return true;
    }

    public async Task<bool> TogglePromotionStatusAsync(int id)
    {
        await _repo.TogglePromotionActiveAsync(id);
        return true;
    }

    public async Task<bool> DeletePromotionAsync(int id)
    {
        await _repo.DeletePromotionAsync(id);
        return true;
    }
    #endregion

    #region Nhân viên & Shipper
    public async Task<List<User>> GetStaffAndShippersAsync(int? roleId = null, string? keyword = null)
    {
        return await _repo.GetStaffAndShippersAsync(roleId, keyword);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _repo.GetUserByIdAsync(id);
    }

    public async Task<List<Role>> GetAssignableRolesAsync()
    {
        return await _repo.GetAssignableRolesAsync();
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateUserAsync(UserEditDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Password))
        {
            return (false, "Vui lòng nhập mật khẩu cho tài khoản mới");
        }

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            RoleId = dto.RoleId,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        try
        {
            await _repo.AddUserAsync(user);
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Lỗi tạo tài khoản (Email hoặc SĐT có thể đã tồn tại): " + ex.Message);
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(UserEditDto dto)
    {
        var existing = await _repo.GetUserByIdAsync(dto.UserId);
        if (existing == null) return (false, "Không tìm thấy người dùng");

        existing.FullName = dto.FullName.Trim();
        existing.Email = dto.Email.Trim().ToLower();
        existing.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
        existing.RoleId = dto.RoleId;
        existing.IsActive = dto.IsActive;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            existing.PasswordHash = _passwordHasher.HashPassword(existing, dto.Password);
        }

        try
        {
            await _repo.UpdateUserAsync(existing);
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, "Lỗi cập nhật: " + ex.Message);
        }
    }

    public async Task<bool> ToggleUserStatusAsync(int id)
    {
        await _repo.ToggleUserActiveAsync(id);
        return true;
    }
    #endregion

    #region Cấu hình Cửa hàng (StoreSettings)
    public async Task<StoreSettingsDto> GetStoreSettingsAsync()
    {
        var open = await _repo.GetSettingValueAsync("STORE_OPEN") ?? "07:00";
        var close = await _repo.GetSettingValueAsync("STORE_CLOSE") ?? "22:30";
        var feeStr = await _repo.GetSettingValueAsync("DELIVERY_FEE") ?? "15000";
        var areas = await _repo.GetSettingValueAsync("DELIVERY_AREAS") ?? "Toàn quốc / Nội thành";

        decimal.TryParse(feeStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal fee);

        return new StoreSettingsDto
        {
            StoreOpen = open,
            StoreClose = close,
            DeliveryFee = fee > 0 ? fee : 15000,
            DeliveryAreas = areas
        };
    }

    public async Task<bool> UpdateStoreSettingsAsync(StoreSettingsDto dto)
    {
        await _repo.SaveOrUpdateSettingAsync("STORE_OPEN", dto.StoreOpen.Trim(), "Giờ mở cửa quán");
        await _repo.SaveOrUpdateSettingAsync("STORE_CLOSE", dto.StoreClose.Trim(), "Giờ đóng cửa quán");
        await _repo.SaveOrUpdateSettingAsync("DELIVERY_FEE", dto.DeliveryFee.ToString(CultureInfo.InvariantCulture), "Phí giao hàng cố định");
        if (!string.IsNullOrWhiteSpace(dto.DeliveryAreas))
        {
            await _repo.SaveOrUpdateSettingAsync("DELIVERY_AREAS", dto.DeliveryAreas.Trim(), "Khu vực phục vụ giao hàng");
        }
        return true;
    }
    #endregion
}
