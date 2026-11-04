using System.ComponentModel.DataAnnotations;

namespace Services.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; } = "";
    }

    public class ProfileViewModel
    {
        [Required]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Phone]
        public string? Phone { get; set; }
    }

    public class AddressViewModel
    {
        public int AddressId { get; set; }

        [Required(ErrorMessage = "Nhập tên người nhận")]
        public string RecipientName { get; set; } = "";

        [Required(ErrorMessage = "Nhập số điện thoại")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Nhập địa chỉ")]
        public string AddressLine { get; set; } = "";

        public string? Ward { get; set; }

        [Required(ErrorMessage = "Nhập thành phố")]
        public string City { get; set; } = "";

        public bool IsDefault { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required]
        public string CurrentPassword { get; set; } = "";

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = "";

        [Required]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; } = "";
    }

    public class ReviewViewModel
    {
        public int OrderItemId { get; set; }

        [Range(1, 5, ErrorMessage = "Đánh giá từ 1 đến 5 sao")]
        public byte Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }
    }
}