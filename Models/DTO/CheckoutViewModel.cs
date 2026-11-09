using System.ComponentModel.DataAnnotations;

namespace Models.DTO
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(120, ErrorMessage = "Họ tên không vượt quá 120 ký tự.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[0-9]{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ (ví dụ: 0987654321).")]
        public string CustomerPhone { get; set; } = string.Empty;

        // DELIVERY hoặc PICKUP (Take Away)
        public string OrderType { get; set; } = "DELIVERY";

        [StringLength(350, ErrorMessage = "Địa chỉ không vượt quá 350 ký tự.")]
        public string? DeliveryAddress { get; set; }

        [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự.")]
        public string? CustomerNote { get; set; }

        // COD, CASH_COUNTER, VNPAY
        public string PaymentMethod { get; set; } = "COD";

        // Mã giảm giá (khuyến mãi)
        [StringLength(30, ErrorMessage = "Mã giảm giá không hợp lệ.")]
        public string? PromotionCode { get; set; }
    }
}
