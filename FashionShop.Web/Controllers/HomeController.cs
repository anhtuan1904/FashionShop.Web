using FashionShop.Web.Data; // Import namespace của DbContext
using FashionShop.Web.Models; // Import namespace của Models
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Cần thiết cho .ToListAsync()
using System.Diagnostics;
using System.Threading.Tasks; // Cần thiết cho Task

namespace FashionShop.Web.Controllers
{
    // HomeController chỉ quản lý các trang công cộng
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FashionShopDbContext _context;

        public HomeController(ILogger<HomeController> logger, FashionShopDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy danh sách banner cho trang chủ
            var banners = await _context.Banners
                                        .Where(b => b.IsActive)
                                        .OrderBy(b => b.SortOrder)
                                        .ToListAsync();

            return View(banners);
        }

        public IActionResult Privacy()
        {
            // Action mặc định cho trang Privacy
            return View();
        }

        [HttpGet]
        public IActionResult HelpAndLegal()
        {
            // Xử lý trang Trợ giúp/Pháp lý (HelpAndLegal.cshtml)
            ViewData["Title"] = "Trung Tâm Trợ Giúp & Pháp Lý";
            // View này mặc định tìm Views/Home/HelpAndLegal.cshtml
            return View();
        }

        // Thêm Action cho trang pháp lý tổng hợp
        [HttpGet]
        public IActionResult Legal()
        {
            // Dựa trên ảnh mẫu UniQlo, trang Legal chứa các mục pháp lý & quyền riêng tư
            ViewData["Title"] = "Pháp Lý & Quyền Riêng Tư";
            return View(); // Views/Home/Legal.cshtml
        }

        // ----------------------------------------------------
        // THÊM CÁC ACTION CHI TIẾT CHO CÁC MỤC TRỢ GIÚP & PHÁP LÝ
        // ----------------------------------------------------

        // Trang thông tin Vận chuyển/Giao hàng
        [HttpGet]
        public IActionResult Shipping()
        {
            ViewData["Title"] = "Thông Tin Vận Chuyển";
            return View(); // Views/Home/Shipping.cshtml
        }

        // Trang thông tin Trả hàng/Hoàn tiền
        [HttpGet]
        public IActionResult Returns()
        {
            ViewData["Title"] = "Chính Sách Trả Hàng & Hoàn Tiền";
            return View(); // Views/Home/Returns.cshtml
        }

        // Trang thông tin Thanh toán
        [HttpGet]
        public IActionResult Payment()
        {
            ViewData["Title"] = "Các Phương Thức Thanh Toán";
            return View(); // Views/Home/Payment.cshtml
        }

        // Trang Hỏi Đáp Thường Gặp
        [HttpGet]
        public IActionResult FAQ()
        {
            ViewData["Title"] = "Câu Hỏi Thường Gặp";
            return View(); // Views/Home/FAQ.cshtml
        }

        // Trang Chính sách Quyền riêng tư (Thường là chi tiết của Legal)
        [HttpGet]
        public IActionResult PrivacyPolicy()
        {
            ViewData["Title"] = "Chính Sách Quyền Riêng Tư";
            return View(); // Views/Home/PrivacyPolicy.cshtml
        }

        // Trang Điều khoản và Điều kiện sử dụng
        [HttpGet]
        public IActionResult TermsAndConditions()
        {
            ViewData["Title"] = "Điều Khoản và Điều Kiện Sử Dụng";
            return View(); // Views/Home/TermsAndConditions.cshtml
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}