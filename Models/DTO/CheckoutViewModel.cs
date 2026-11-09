using System.ComponentModel.DataAnnotations;

namespace Models.DTO
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên người nhận.")]
        [StringLength(120, ErrorMessage = "Họ tên không vượt quá 120 ký tự.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[0-9]{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ (ví dụ: 0987654321).")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng chi tiết.")]
        [StringLength(350, ErrorMessage = "Địa chỉ không vượt quá 350 ký tự.")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự.")]
        public string? CustomerNote { get; set; }

        public string PaymentMethod { get; set; } = "COD";
    }
}
