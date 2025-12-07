using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace FashionShop.Web.Models
{
    // Lớp ApplicationUser mở rộng IdentityUser để thêm các trường tùy chỉnh
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [PersonalData]
        [StringLength(255)]
        public string Address { get; set; } = string.Empty;

        [PersonalData]
        [StringLength(100)]
        public string Ward { get; set; } = string.Empty; // Phường/Xã

        [PersonalData]
        [StringLength(100)]
        public string District { get; set; } = string.Empty; // Quận/Huyện

        [PersonalData]
        [StringLength(100)]
        public string City { get; set; } = string.Empty; // Tỉnh/Thành phố

        [PersonalData]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [PersonalData]
        [StringLength(10)]
        public string Gender { get; set; } = "Other"; // Giới tính (ví dụ: Male, Female, Other)

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        // Trường cho biết người dùng có muốn nhận email marketing không
        public bool ReceiveMarketingEmail { get; set; } = false;

        // Dữ liệu mã vạch (Barcode/QR Code) - Giả định là một chuỗi Base64 hoặc ID
        [StringLength(50)]
        public string BarcodeData { get; set; } = string.Empty;
    }
}