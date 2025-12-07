using System.ComponentModel.DataAnnotations;

namespace FashionShop.Web.Models.ViewModels
{
    /// <summary>
    /// ViewModel cho Bước 1: Kiểm tra sự tồn tại của Email.
    /// Được sử dụng trong AccountController.CheckEmailExistence.
    /// </summary>
    public class EmailCheckModel
    {
        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordImmediatelyModel
    {
        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu mới là bắt buộc.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải dài tối thiểu {2} ký tự.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc.")]
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        // Đặt [Compare] trên Property (thuộc tính) sẽ khắc phục lỗi.
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}