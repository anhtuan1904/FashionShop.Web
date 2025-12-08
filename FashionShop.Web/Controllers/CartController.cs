using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
// Đảm bảo namespace này chứa định nghĩa ErrorViewModel
using FashionShop.Web.Models;

namespace FashionShop.Web.Controllers
{
    // Controller xử lý các tác vụ liên quan đến Giỏ hàng
    public class CartController : Controller
    {
        private readonly ILogger<CartController> _logger;

        // Inject ILogger
        public CartController(ILogger<CartController> logger)
        {
            _logger = logger;
        }

        // Action mặc định để hiển thị trang giỏ hàng. 
        // Action này tương ứng với Views/Cart/Index.cshtml
        public IActionResult Index()
        {
            // Logic lấy dữ liệu giỏ hàng (thường từ Session hoặc Cookie) sẽ được thêm tại đây
            // để truyền dữ liệu thực tế vào View (Views/Cart/Index.cshtml).
            _logger.LogInformation("Người dùng truy cập trang Giỏ hàng.");
            return View();
        }

        // Bạn có thể thêm các Actions khác như:
        // [HttpPost]
        // public IActionResult AddToCart(int productId) { ... }
        // public IActionResult UpdateQuantity(int itemId, int quantity) { ... }
        // public IActionResult RemoveItem(int itemId) { ... }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
