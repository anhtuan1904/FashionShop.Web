using System;

namespace FashionShop.Web.Areas.Admin.Models.ViewModels.Customer
{
    public class CustomerAccountViewModel
    {
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Status { get; set; } = null!;      // Hoạt động / Khóa
        public DateTime? LastLogin { get; set; }         // mình sẽ dùng ngày mua hàng gần nhất
        public string MemberLevel { get; set; } = "Thường"; // Thường / VIP (tính từ số đơn hàng)
    }
}
