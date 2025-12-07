using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using FashionShop.Web.Areas.Admin.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System.Linq;
using FashionShop.Web.Models; // ⭐ ĐÃ THÊM: Cần thiết để tham chiếu ApplicationUser

namespace FashionShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    public class AccountController : Controller
    {
        // ⭐ ĐÃ SỬA: Thay thế IdentityUser bằng ApplicationUser ⭐
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly ILogger<AccountController> _logger;
        private const string AdminRole = "Admin";

        public AccountController(
            // ⭐ ĐÃ SỬA: Thay thế IdentityUser bằng ApplicationUser trong Constructor ⭐
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        /// <summary>
        /// Hiển thị trang đăng nhập.
        /// </summary>
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Nếu người dùng đã đăng nhập, chuyển hướng thẳng đến trang quản trị
            if (_signInManager.IsSignedIn(User))
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        /// <summary>
        /// Xử lý logic đăng nhập - TRẢ VỀ JSON
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            _logger.LogInformation("=== ADMIN LOGIN POST - BẮT ĐẦU ===");
            _logger.LogInformation("ModelState.IsValid: {IsValid}", ModelState.IsValid);

            // Xác định URL redirect an toàn
            string redirectUrl;
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                redirectUrl = returnUrl;
            }
            else
            {
                // Mặc định chuyển hướng đến trang Admin/Home/Index
                redirectUrl = "/Admin/Home/Index";
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("❌ ModelState không hợp lệ");
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new
                {
                    success = false,
                    message = string.Join(" ", errors)
                });
            }

            // Tìm user theo email. Trả về ApplicationUser
            var user = await _userManager.FindByEmailAsync(model.Email);

            // Xử lý khi user không tồn tại HOẶC không có password (chỉ login bằng dịch vụ ngoài)
            if (user == null)
            {
                _logger.LogWarning("❌ Không tìm thấy user: {Email}", model.Email);
                return Json(new
                {
                    success = false,
                    message = "Email hoặc mật khẩu không đúng."
                });
            }

            _logger.LogInformation("✅ Tìm thấy user: {UserName}", user.UserName);

            // Thử đăng nhập bằng mật khẩu
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName ?? user.Email!, // Dùng UserName hoặc Email để đăng nhập
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                _logger.LogInformation("✅ Đăng nhập thành công");

                // Kiểm tra role Admin
                var isAdmin = await _userManager.IsInRoleAsync(user, AdminRole);

                if (isAdmin)
                {
                    _logger.LogInformation("✅ User có role Admin - Redirect: {Url}", redirectUrl);
                    return Json(new
                    {
                        success = true,
                        redirectUrl = redirectUrl,
                        message = "Đăng nhập thành công!"
                    });
                }

                // Không phải Admin -> đăng xuất người dùng ngay lập tức
                _logger.LogWarning("❌ User KHÔNG có role Admin");
                await _signInManager.SignOutAsync();
                return Json(new
                {
                    success = false,
                    message = "Tài khoản không có quyền truy cập trang Admin."
                });
            }

            // Xử lý các trường hợp đăng nhập thất bại
            string errorMessage = "Email hoặc mật khẩu không đúng.";
            if (result.IsLockedOut)
            {
                _logger.LogWarning("❌ Tài khoản bị khóa");
                errorMessage = "Tài khoản đã bị khóa.";
            }
            else if (result.IsNotAllowed)
            {
                _logger.LogWarning("❌ Đăng nhập không được phép");
                errorMessage = "Đăng nhập không được phép (chưa xác thực email).";
            }
            else
            {
                _logger.LogWarning("❌ Sai mật khẩu");
            }

            return Json(new { success = false, message = errorMessage });
        }

        /// <summary>
        /// Xử lý đăng xuất.
        /// </summary>
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("✅ User đã đăng xuất");
            TempData["Message"] = "Bạn đã đăng xuất thành công.";
            return RedirectToAction("Login", "Account", new { area = "Admin" });
        }
    }
}