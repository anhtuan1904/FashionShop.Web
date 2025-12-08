using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới truy cập được
    public class HomeController : Controller
    {
        /// <summary>
        /// Trang chủ Admin Dashboard
        /// </summary>
        public IActionResult Index()
        {
            ViewData["Title"] = "Trang Quản Trị";
            return View();
        }

        /// <summary>
        /// Trang Access Denied (nếu cần)
        /// </summary>
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}