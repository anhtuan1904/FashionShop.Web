using Microsoft.AspNetCore.Mvc;

namespace FashionShop.Web.Controllers
{
    // Controller này chịu trách nhiệm quản lý danh sách sản phẩm yêu thích (Wishlist)
    public class WishlistController : Controller
    {
        // Action mặc định để hiển thị trang danh sách yêu thích
        public IActionResult Index()
        {
            // Trong thực tế, bạn sẽ lấy danh sách sản phẩm yêu thích của người dùng từ Database hoặc Session ở đây.
            return View(); // Trả về Views/Wishlist/Index.cshtml
        }

        // Action để thêm một sản phẩm vào danh sách yêu thích
        [HttpPost]
        public IActionResult Add(int productId)
        {
            // Logic: Kiểm tra xem người dùng đã đăng nhập chưa.
            // Sau đó, thêm productId vào cơ sở dữ liệu (hoặc Session) cho người dùng hiện tại.

            // Ví dụ mô phỏng:
            Console.WriteLine($"Đã thêm sản phẩm có ID: {productId} vào Wishlist.");

            // Sau khi thêm, chuyển hướng người dùng trở lại trang hiện tại (hoặc trang Wishlist)
            return RedirectToAction("Index");
        }

        // Action để xóa một sản phẩm khỏi danh sách yêu thích
        [HttpPost]
        public IActionResult Remove(int productId)
        {
            // Logic: Xóa sản phẩm có productId khỏi danh sách yêu thích của người dùng.

            // Ví dụ mô phỏng:
            Console.WriteLine($"Đã xóa sản phẩm có ID: {productId} khỏi Wishlist.");

            // Sau khi xóa, chuyển hướng người dùng trở lại trang Wishlist
            return RedirectToAction("Index");
        }
    }
}
