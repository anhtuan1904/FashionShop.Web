using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using FashionShop.Web.Areas.Admin.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace FashionShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AdminRole)] // MẶC ĐỊNH: tất cả action trong controller này đều cần role Admin
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private const string AdminRole = "Admin";

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        /// <summary>
        /// Trang quản lý khách hàng (Admin)
        /// </summary>
        [HttpGet]
        public IActionResult Customer()
        {
            // View: Areas/Admin/Views/Account/Customer.cshtml
            return View();
        }

        /// <summary>
        /// URL mặc định sau khi đăng nhập admin thành công
        /// </summary>
        private string GetDefaultAdminUrl()
        {
            // Bạn có thể đổi sang trang nào bạn muốn: Customer, Dashboard, Stock...
            var url = Url.Action("Customer", "Account", new { area = "Admin" });
            return string.IsNullOrEmpty(url) ? "/Admin" : url;
        }

        /// <summary>
        /// Hiển thị trang đăng nhập (CHO PHÉP ANONYMOUS)
        /// </summary>
        [HttpGet]
        [AllowAnonymous] // override Authorize(Admin) ở trên class
        public IActionResult Login(string? returnUrl = null)
        {
            // Nếu người dùng đã đăng nhập, chuyển hướng thẳng đến trang quản trị
            if (_signInManager.IsSignedIn(User))
            {
                var defaultAdminUrl = GetDefaultAdminUrl();
                return Redirect(defaultAdminUrl);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        /// <summary>
        /// Xử lý logic đăng nhập - trả về JSON cho AJAX (CHO PHÉP ANONYMOUS)
        /// </summary>
        [HttpPost]
        [AllowAnonymous] // override Authorize(Admin) ở trên class
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            _logger.LogInformation("=== LOGIN POST - BẮT ĐẦU ===");
            _logger.LogInformation("Email: {Email}", model?.Email ?? "NULL");
            _logger.LogInformation("ModelState.IsValid: {IsValid}", ModelState.IsValid);

            // Xác định URL redirect an toàn
            string defaultAdminUrl = GetDefaultAdminUrl();
            string redirectUrl;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                redirectUrl = returnUrl;
            }
            else
            {
                // Không có ReturnUrl => luôn đưa về trang admin mặc định
                redirectUrl = defaultAdminUrl;
            }

            _logger.LogInformation("Redirect URL sẽ là: {Url}", redirectUrl);

            // Kiểm tra ModelState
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

            // Tìm user theo email
            var user = await _userManager.FindByEmailAsync(model.Email);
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

            // Thử đăng nhập
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName ?? user.Email!,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                _logger.LogInformation("✅ Đăng nhập thành công");

                // Kiểm tra role Admin
                var isAdmin = await _userManager.IsInRoleAsync(user, AdminRole);
                _logger.LogInformation("Is Admin: {IsAdmin}", isAdmin);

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

                // Không phải Admin -> đăng xuất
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
                errorMessage = "Đăng nhập không được phép.";
            }
            else
            {
                _logger.LogWarning("❌ Sai mật khẩu");
            }

            return Json(new { success = false, message = errorMessage });
        }

        /// <summary>
        /// Xử lý đăng xuất (chỉ người đã đăng nhập mới gọi được, vì class đã [Authorize]).
        /// </summary>
        [HttpPost]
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
