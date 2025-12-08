using Microsoft.AspNetCore.Mvc;

namespace FashionShop.Web.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            // Thiết lập ViewData để ẩn header
            ViewData["HideHeader"] = true;
            return View();
        }

        public IActionResult Register()
        {
            // Tương tự, nếu bạn muốn ẩn header trên trang đăng ký
            ViewData["HideHeader"] = true;
            return View();
        }
        public IActionResult ForgotPassword()
        {
            ViewData["HideHeader"] = true; // Đảm bảo header ẩn
            return View();
        }
    }
}
