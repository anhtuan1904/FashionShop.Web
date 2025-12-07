using FashionShop.Web.Data; // Import namespace của DbContext
using FashionShop.Web.Models; // Import namespace của Models
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Cần thiết cho .ToListAsync()
using System.Diagnostics;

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
            return View(); // Views/Home/Legal.cshtml
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}