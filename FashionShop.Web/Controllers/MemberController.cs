using FashionShop.Web.Data;
using FashionShop.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ApplicationUser = FashionShop.Web.Models.ApplicationUser;

namespace FashionShop.Web.Controllers
{
    [Authorize(AuthenticationSchemes = "ClientAuthScheme")]
    public class MemberController : Controller
    {
        private readonly FashionShopDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MemberController(FashionShopDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ============================
        // PROFILE
        // ============================
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            var model = new ProfileViewModel
            {
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FullName = user.FullName,
                Address = user.Address,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                RegistrationDate = user.RegistrationDate,
                ReceiveMarketingEmail = user.ReceiveMarketingEmail
            };

            ViewData["ActiveMenu"] = "Hồ sơ";
            return View("~/Views/Member/Profile.cshtml", model);
        }

        // ============================
        // EDIT PROFILE
        // ============================
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            var model = new ProfileViewModel
            {
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FullName = user.FullName,
                Address = user.Address,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                ReceiveMarketingEmail = user.ReceiveMarketingEmail
            };

            ViewData["ActiveMenu"] = "Chỉnh sửa hồ sơ";
            return View("~/Views/Member/Settings/EditProfile.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ActiveMenu"] = "Chỉnh sửa hồ sơ";
                return View("~/Views/Member/Settings/EditProfile.cshtml", model);
            }

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            // Update mượt
            user.PhoneNumber = model.PhoneNumber;
            user.FullName = model.FullName;
            user.Address = model.Address;
            user.BirthDate = model.BirthDate;
            user.Gender = model.Gender;
            user.ReceiveMarketingEmail = model.ReceiveMarketingEmail;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Hồ sơ của bạn đã được cập nhật thành công.";
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            ViewData["ActiveMenu"] = "Chỉnh sửa hồ sơ";
            return View("~/Views/Member/Settings/EditProfile.cshtml", model);
        }

        // ============================
        // OTHER PAGES
        // ============================
        public IActionResult Coupons()
        {
            ViewData["ActiveMenu"] = "Phiếu giảm giá";
            return View("~/Views/Member/Coupons.cshtml");
        }

        public IActionResult PurchaseHistory()
        {
            ViewData["ActiveMenu"] = "Lịch sử mua hàng";
            return View("~/Views/Member/PurchaseHistory.cshtml");
        }

        public IActionResult OrderHistory()
        {
            ViewData["ActiveMenu"] = "Lịch sử đơn hàng";
            return View("~/Views/Member/OrderHistory.cshtml");
        }

        public IActionResult OnlineSurvey()
        {
            ViewData["ActiveMenu"] = "Khảo Sát";
            return View("~/Views/Member/OnlineSurvey.cshtml");
        }

        public IActionResult AddressBook()
        {
            ViewData["ActiveMenu"] = "Sổ địa chỉ";
            return View("~/Views/Member/Settings/AddressBook.cshtml");
        }

        public IActionResult PrivacySettings()
        {
            ViewData["ActiveMenu"] = "Tin nhắn";
            return View("~/Views/Member/Settings/PrivacySettings.cshtml");
        }

        public IActionResult ChangePassword()
        {
            ViewData["ActiveMenu"] = "Thay đổi mật khẩu";
            return View("~/Views/Member/Settings/ChangePassword.cshtml");
        }

        public IActionResult MyCard()
        {
            ViewData["ActiveMenu"] = "Thẻ của tôi";
            return View("~/Views/Member/Settings/MyCard.cshtml");
        }

        public IActionResult DeleteAccount()
        {
            ViewData["ActiveMenu"] = "Hủy bỏ";
            return View("~/Views/Member/Settings/DeleteAccount.cshtml");
        }
    }
}

