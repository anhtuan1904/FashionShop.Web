using System.ComponentModel.DataAnnotations;

namespace FashionShop.Web.Models.ViewModels
{
    /// <summary>
    /// ViewModel dùng cho trang Đặt lại mật khẩu (khi click vào link từ email).
    /// </summary>
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
        [Display(Name = "Địa chỉ Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Mật khẩu phải dài tối thiểu {2} ký tự.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu và mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Các trường ẩn dùng để truyền dữ liệu đặt lại mật khẩu của Identity.
        public string Code { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
    }
}