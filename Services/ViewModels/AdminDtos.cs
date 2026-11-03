using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Services.ViewModels;

public class AdminDashboardSummaryDto
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int CompletedOrders { get; set; }
    public int PendingOrders { get; set; }
    public int DeliveringOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int TotalProducts { get; set; }
    public int ActivePromotions { get; set; }
    public int TotalStaffAndShippers { get; set; }

    public List<TopProductDto> TopSellingProducts { get; set; } = new();
    public List<DailyRevenueDto> DailyRevenues { get; set; } = new();
    public List<MonthlyRevenueDto> MonthlyRevenues { get; set; } = new();
    public List<OrderStatusStatDto> StatusStats { get; set; } = new();
    public List<RecentOrderDto> RecentOrders { get; set; } = new();
}

public class TopProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int TotalSold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class DailyRevenueDto
{
    public string DateLabel { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class MonthlyRevenueDto
{
    public string MonthLabel { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class OrderStatusStatDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class RecentOrderDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string OrderType { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
}

public class ProductEditDto
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [MaxLength(150, ErrorMessage = "Tên không được quá 150 ký tự")]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    public int CategoryId { get; set; }

    [MaxLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; } = true;

    // Giá theo từng size: S, M, L
    [Range(0, 10000000, ErrorMessage = "Giá size S không hợp lệ")]
    public decimal? PriceS { get; set; }
    public bool HasSizeS { get; set; } = false;

    [Range(0, 10000000, ErrorMessage = "Giá size M không hợp lệ")]
    public decimal? PriceM { get; set; }
    public bool HasSizeM { get; set; } = true;

    [Range(0, 10000000, ErrorMessage = "Giá size L không hợp lệ")]
    public decimal? PriceL { get; set; }
    public bool HasSizeL { get; set; } = true;

    // Topping được chọn cho sản phẩm này
    public List<int> SelectedToppingIds { get; set; } = new();
}

public class PromotionEditDto
{
    public int PromotionId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã giảm giá")]
    [MaxLength(30, ErrorMessage = "Mã tối đa 30 ký tự")]
    public string Code { get; set; } = string.Empty;

    [Required]
    public string DiscountType { get; set; } = "PERCENT"; // 'PERCENT' or 'FIXED'

    [Required(ErrorMessage = "Vui lòng nhập giá trị giảm")]
    [Range(1, 100000000, ErrorMessage = "Giá trị giảm phải lớn hơn 0")]
    public decimal DiscountValue { get; set; }

    [Range(0, 100000000, ErrorMessage = "Đơn tối thiểu không âm")]
    public decimal MinOrderAmount { get; set; } = 0;

    [Range(0, 100000000, ErrorMessage = "Giảm tối đa không âm")]
    public decimal? MaxDiscount { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
    public DateTime StartAt { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc")]
    public DateTime EndAt { get; set; } = DateTime.Today.AddDays(30);

    public int? UsageLimit { get; set; }

    public int UsedCount { get; set; } = 0;

    public bool IsActive { get; set; } = true;
}

public class UserEditDto
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn vai trò")]
    public int RoleId { get; set; } // 2: STAFF, 3: SHIPPER

    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [MaxLength(120, ErrorMessage = "Tối đa 120 ký tự")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    public string? Phone { get; set; }

    [MaxLength(100, ErrorMessage = "Mật khẩu tối đa 100 ký tự")]
    public string? Password { get; set; }

    public bool IsActive { get; set; } = true;
}

public class StoreSettingsDto
{
    [Required(ErrorMessage = "Vui lòng nhập giờ mở cửa")]
    public string StoreOpen { get; set; } = "07:00";

    [Required(ErrorMessage = "Vui lòng nhập giờ đóng cửa")]
    public string StoreClose { get; set; } = "22:30";

    [Required(ErrorMessage = "Vui lòng nhập phí giao hàng")]
    [Range(0, 1000000, ErrorMessage = "Phí giao hàng không hợp lệ")]
    public decimal DeliveryFee { get; set; } = 15000;

    public string? DeliveryAreas { get; set; } = "Nội thành";
}
