using FashionShop.Web.Data; // Import namespace của DbContext
using FashionShop.Web.Models; // Import namespace của Models
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Cần thiết cho .ToListAsync()
using System.Diagnostics;

namespace FashionShop.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FashionShopDbContext _context; // Khai báo DbContext

        // Constructor để inject DbContext
        public HomeController(ILogger<HomeController> logger, FashionShopDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy danh sách banner từ database, sắp xếp theo SortOrder và chỉ lấy banner đang hoạt động
            var banners = await _context.Banners
                                        .Where(b => b.IsActive)
                                        .OrderBy(b => b.SortOrder)
                                        .ToListAsync();

            // Truyền danh sách banner sang View
            return View(banners);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
