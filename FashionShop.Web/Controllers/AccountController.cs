using FashionShop.Web.Models; // ApplicationUser
using FashionShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FashionShop.Web.Controllers
{
    // Định nghĩa tên scheme đã cấu hình trong Program.cs
    public static class AuthConstants
    {
        public const string ClientAuthScheme = "ClientAuthScheme";
    }

    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;

        // CẬP NHẬT CONSTRUCTOR 
        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        // --------------------------------------------------------------------------------
        // #region 1. LOGIN Actions
        // --------------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["HideHeader"] = true;
            // ⭐ ĐÃ SỬA: Đảm bảo ReturnUrl được truyền vào ViewModel
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // Action Login TRUYỀN THỐNG (Giữ nguyên cho Form POST, có [ValidateAntiForgeryToken])
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["HideHeader"] = true;
                return View(model);
            }

            // 1. Đăng nhập bằng Identity
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    // 2. Ghi đè hoặc thêm ClientAuthScheme 
                    await _signInManager.SignOutAsync();
                    await SignInUserWithClientScheme(user);

                    // 3. Chuyển hướng
                    if (Url.IsLocalUrl(model.ReturnUrl))
                    {
                        return Redirect(model.ReturnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError(string.Empty, "Đăng nhập không hợp lệ.");
            ViewData["HideHeader"] = true;
            return View(model);
        }

        // ⭐ ĐÃ THÊM/SỬA: Action Xử lý ĐĂNG NHẬP bằng AJAX JSON (KHÔNG có [ValidateAntiForgeryToken])
        [HttpPost]
        [ActionName("LoginAjax")] // Đặt tên Action khác để tránh xung đột với Form truyền thống
        [Consumes("application/json")]
        public async Task<IActionResult> LoginAjax([FromBody] LoginViewModel model)
        {
            // ⭐ LƯU Ý: Phải đảm bảo ViewModel LoginViewModel có thuộc tính ReturnUrl để nhận dữ liệu từ AJAX.
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Dữ liệu đăng nhập không hợp lệ.";

                return BadRequest(new { success = false, message = errors });
            }

            // 1. Đăng nhập bằng Identity
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe, // Giả định RememberMe có trong ViewModel và được truyền qua JSON
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    // 2. Chuyển sang ClientAuthScheme
                    await _signInManager.SignOutAsync();
                    await SignInUserWithClientScheme(user);

                    // 3. Trả về JSON cho AJAX
                    return Json(new
                    {
                        success = true,
                        message = "Đăng nhập thành công!",
                        redirectUrl = Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl : Url.Action("Index", "Home")
                    });
                }
            }

            // Lỗi đăng nhập không hợp lệ
            return Unauthorized(new { success = false, message = "Email hoặc mật khẩu không đúng." });
        }

        // #endregion

        // --------------------------------------------------------------------------------
        // #region 2. REGISTER Actions (Giữ nguyên)
        // --------------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Register()
        {
            ViewData["HideHeader"] = true;
            return View();
        }

        [HttpPost]
        [Consumes("application/json")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            // 1. Kiểm tra Model State (Validation cơ bản)
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Dữ liệu đăng ký không hợp lệ.";

                // ⭐ TRẢ VỀ BadRequest ĐỂ AJAX BẮT LỖI 400
                return BadRequest(new { success = false, message = errors });
            }

            var newUser = new ApplicationUser
            {
                // ⭐ LƯU Ý: ASP.NET Identity yêu cầu UserName là duy nhất. 
                // Thường dùng Email cho cả UserName và Email.
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName,
                // ⭐ Đảm bảo BirthDate được xử lý đúng (chuyển từ string JSON sang DateTime trong ViewModel)
                BirthDate = model.BirthDate,
                Gender = model.Gender,
                RegistrationDate = DateTime.UtcNow
            };

            // 2. Thực hiện đăng ký
            var result = await _userManager.CreateAsync(newUser, model.Password);

            if (result.Succeeded)
            {
                return Json(new
                {
                    success = true,
                    message = "Đăng ký thành công! Vui lòng đăng nhập.",
                    redirectUrl = Url.Action("Login", "Account")
                });
            }
            else
            {
                // 3. Xử lý lỗi Identity chi tiết (ví dụ: Password quá yếu, Email đã tồn tại)
                var errors = result.Errors.Select(e => e.Description).ToList();
                var errorMessage = errors.FirstOrDefault() ?? "Lỗi đăng ký không xác định.";

                // ⭐ TRẢ VỀ BadRequest KHI CÓ LỖI IDENTITY
                return BadRequest(new
                {
                    success = false,
                    message = errorMessage,
                    allErrors = errors // Trả về tất cả các lỗi để dễ debug
                });
            }
        }
        // #endregion

        // --------------------------------------------------------------------------------
        // #region 3. FORGOT PASSWORD Actions
        // --------------------------------------------------------------------------------

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ViewData["HideHeader"] = true;
            return View();
        }

        /// <summary>
        /// ⭐ ENDPOINT ĐÃ SỬA (Bước 1): Kiểm tra sự tồn tại của Email.
        /// </summary>
        [HttpPost]
        [Consumes("application/json")]
        [ActionName("CheckEmailExistence")]
        public async Task<IActionResult> CheckEmailExistence([FromBody] ForgotPasswordViewModel model) // Giả định ForgotPasswordViewModel chỉ có Email
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Email không hợp lệ.";
                return Json(new { success = false, message = errors });
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                // Hành vi bảo mật: thông báo chung chung
                return Json(new { success = false, message = "Không tìm thấy tài khoản tương ứng." });
            }

            // Trả về thành công và chuyển hướng đến trang nhập mật khẩu mới (ResetPasswordImmediatelyView)
            return Json(new
            {
                success = true,
                redirectUrl = Url.Action("ResetPasswordImmediatelyView", "Account", new { email = model.Email })
            });
        }

        /// <summary>
        /// ⭐ ACTION MỚI (Bước 2 - GET): Hiển thị form nhập mật khẩu mới.
        /// </summary>
        [HttpGet]
        public IActionResult ResetPasswordImmediatelyView(string email)
        {
            ViewData["HideHeader"] = true;
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(nameof(ForgotPassword));
            }

            // Giả định ResetPasswordImmediatelyModel có thuộc tính Email
            var model = new ResetPasswordImmediatelyModel { Email = email };

            return View(model);
        }

        /// <summary>
        /// ⭐ ENDPOINT (Bước 2 - POST): Thực hiện đặt lại mật khẩu ngay lập tức.
        /// </summary>
        [HttpPost]
        [Consumes("application/json")]
        [ActionName("ResetPasswordImmediately")]
        public async Task<IActionResult> ResetPasswordImmediately([FromBody] ResetPasswordImmediatelyModel model) // Giả định có Email, NewPassword, ConfirmPassword
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại mật khẩu.";

                return BadRequest(new { success = false, message = errors });
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                return BadRequest(new { success = false, message = "Lỗi hệ thống: Không tìm thấy tài khoản để đặt lại mật khẩu." });
            }

            // ⭐ ĐIỂM QUAN TRỌNG: Đảm bảo sử dụng hàm chuẩn của Identity
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (result.Succeeded)
            {
                // Cập nhật Security Stamp để vô hiệu hóa các phiên cũ
                await _userManager.UpdateSecurityStampAsync(user);

                return Json(new
                {
                    success = true,
                    message = "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập ngay bây giờ.",
                    redirectUrl = Url.Action("Login", "Account")
                });
            }
            else
            {
                var errors = result.Errors.Select(e => e.Description).FirstOrDefault() ?? "Lỗi đặt lại mật khẩu không xác định. Vui lòng thử mật khẩu khác.";
                return BadRequest(new { success = false, message = errors });
            }
        }

        // Action ForgotPassword (POST) cũ, giữ nguyên
        [HttpPost]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordViewModel model)
        {
            return Json(new { success = true, message = "Chức năng này đã được thay thế bằng luồng đặt lại mật khẩu ngay lập tức." });
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            ViewData["HideHeader"] = true;
            return View();
        }

        // #endregion

        // --------------------------------------------------------------------------------
        // #region 4. RESET PASSWORD Actions (Luồng cũ - Giữ nguyên)
        // --------------------------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string code = null, string userId = null)
        {
            ViewData["HideHeader"] = true;

            if (code == null || userId == null)
            {
                return View("Error");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return View("Error");
            }

            var model = new ResetPasswordViewModel
            {
                Email = user.Email,
                UserId = userId,
                Code = code
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            ViewData["HideHeader"] = true;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

            try
            {
                var tokenBytes = WebEncoders.Base64UrlDecode(model.Code);
                var token = Encoding.UTF8.GetString(tokenBytes);

                var result = await _userManager.ResetPasswordAsync(user, token, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.UpdateSecurityStampAsync(user);
                    await _signInManager.SignOutAsync();

                    return RedirectToAction(nameof(ResetPasswordConfirmation));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            catch (FormatException)
            {
                ModelState.AddModelError(string.Empty, "Mã đặt lại không hợp lệ.");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            ViewData["HideHeader"] = true;
            return View();
        }

        // #endregion

        // --------------------------------------------------------------------------------
        // #region 5. PROFILE Actions (MỚI: Hiển thị và Cập nhật hồ sơ)
        // --------------------------------------------------------------------------------

        /// <summary>
        /// Hiển thị thông tin cá nhân của người dùng hiện tại.
        /// </summary>
        [HttpGet]
        [Authorize(AuthenticationSchemes = AuthConstants.ClientAuthScheme)]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                // Nếu không tìm thấy user, đăng xuất và chuyển về trang chủ
                await HttpContext.SignOutAsync(AuthConstants.ClientAuthScheme);
                return RedirectToAction("Index", "Home");
            }

            // Ánh xạ ApplicationUser sang ProfileViewModel
            var model = new ProfileViewModel
            {
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FullName = user.FullName,
                Address = user.Address,
                Ward = user.Ward,
                District = user.District,
                City = user.City,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                RegistrationDate = user.RegistrationDate,
                ReceiveMarketingEmail = user.ReceiveMarketingEmail,
                BarcodeData = user.BarcodeData // Giả định ApplicationUser có BarcodeData
            };

            // ⭐ Vì Profile được xem là trang thành viên, nên Layout mặc định có thể là _MemberLayout
            // Layout sẽ được định nghĩa lại trong Profile.cshtml
            return View(model);
        }

        /// <summary>
        /// Chuyển hướng đến trang chỉnh sửa hồ sơ.
        /// (Giả định sẽ có EditProfile.cshtml để nhập liệu)
        /// </summary>
        [HttpGet]
        [Authorize(AuthenticationSchemes = AuthConstants.ClientAuthScheme)]
        public async Task<IActionResult> EditProfile()
        {
            // ⭐ THỰC HIỆN LOGIC LẤY DỮ LIỆU VÀ TRẢ VỀ VIEW CHỈNH SỬA
            // Hiện tại chỉ Redirect để khớp với asp-action trong Profile.cshtml
            // Giả định có EditProfileViewModel và View EditProfile.cshtml
            return View("EditProfile");
        }

        // #endregion

        // --------------------------------------------------------------------------------
        // #region 6. LOGOUT Actions (Giữ nguyên)
        // --------------------------------------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(AuthConstants.ClientAuthScheme);
            return RedirectToAction("Index", "Home");
        }

        // #endregion

        // --------------------------------------------------------------------------------
        // #region 7. HELPER Methods (Authentication Schemes - Giữ nguyên)
        // --------------------------------------------------------------------------------

        private async Task SignInUserWithClientScheme(ApplicationUser user)
        {
            string GetBirthDateClaim(DateTime? birthDate)
            {
                if (birthDate.HasValue && birthDate.Value != DateTime.MinValue)
                {
                    return birthDate.Value.ToString("yyyy-MM-dd");
                }
                return string.Empty;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email),
                new Claim("FullName", user.FullName ?? string.Empty),
                new Claim("Gender", user.Gender ?? string.Empty),
                new Claim("BirthDate", GetBirthDateClaim(user.BirthDate)),
                // Thêm các claim về địa chỉ để truy cập nhanh
                new Claim("Address", user.Address ?? string.Empty),
                new Claim("Ward", user.Ward ?? string.Empty),
                new Claim("District", user.District ?? string.Empty),
                new Claim("City", user.City ?? string.Empty)
            };

            var claimsIdentity = new ClaimsIdentity(claims, AuthConstants.ClientAuthScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                AuthConstants.ClientAuthScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        private async Task ReSignInUserWithClientScheme(ApplicationUser user)
        {
            await HttpContext.SignOutAsync(AuthConstants.ClientAuthScheme);
            await SignInUserWithClientScheme(user);
        }

        // #endregion
    }
}