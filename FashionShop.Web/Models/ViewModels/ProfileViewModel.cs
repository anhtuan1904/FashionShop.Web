using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System;

namespace FashionShop.Web.Models.ViewModels
{
    // ==========================================================
    // 4. PROFILE VIEW MODEL (THÔNG TIN NGƯỜI DÙNG)
    // ==========================================================
    public class ProfileViewModel
    {
        // ID của người dùng (Thường được sử dụng để định danh, có thể ẩn)
        public string Id { get; set; }

        [Display(Name = "Họ và Tên")]
        [Required(ErrorMessage = "Họ và tên là bắt buộc.")]
        public string FullName { get; set; }

        [Display(Name = "Địa chỉ Email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; }

        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        // ⭐ Giữ nguyên DateTime non-nullable để khớp với logic Controller hiện tại của bạn ⭐
        public DateTime? BirthDate { get; set; } // Đã chuyển thành nullable để khớp với ApplicationUser

        [Display(Name = "Giới tính")]
        public string Gender { get; set; }

        // --- CÁC TRƯỜNG ĐỊA CHỈ ĐƯỢC BỔ SUNG ĐỂ KHỚP VỚI RAZOR VIEW ---

        [Display(Name = "Tỉnh/Thành phố")]
        public string City { get; set; }

        [Display(Name = "Quận/Huyện")]
        public string District { get; set; }

        [Display(Name = "Phường/Xã")]
        public string Ward { get; set; }

        [Display(Name = "Chi tiết Địa chỉ")]
        [Required(ErrorMessage = "Chi tiết địa chỉ là bắt buộc.")]
        public string Address { get; set; }

        // --- CÁC TRƯỜNG KHÁC ---

        [Display(Name = "Ngày đăng ký")]
        public DateTime RegistrationDate { get; set; }

        [Display(Name = "Nhận Email Marketing")]
        public bool ReceiveMarketingEmail { get; set; }

        // Trường này cần thiết để khớp với logic ánh xạ trong Profile() Action
        public string BarcodeData { get; set; }
    }
}