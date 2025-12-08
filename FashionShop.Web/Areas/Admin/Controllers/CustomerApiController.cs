using FashionShop.Web.Areas.Admin.Models.ViewModels.Customer;
using FashionShop.Web.Data;
using FashionShop.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FashionShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CustomerApiController : ControllerBase
    {
        private readonly FashionShopDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CustomerApiController(FashionShopDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ================== MODULE 1: THÔNG TIN KHÁCH HÀNG ==================

        [HttpGet]
        public async Task<IActionResult> GetCustomers(string? search)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(c =>
                    c.FullName.ToLower().Contains(search) ||
                    c.Email.ToLower().Contains(search) ||
                    (c.PhoneNumber != null && c.PhoneNumber.Contains(search)));
            }

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CustomerInfoViewModel
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    Address = c.Address,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return Ok(data);
        }

        public class UpsertCustomerRequest
        {
            public int? Id { get; set; }
            public string FullName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string? PhoneNumber { get; set; }
            public string? Address { get; set; }
        }

        /// <summary>
        /// Tạo mới hoặc cập nhật customer (dùng chung)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveCustomer([FromBody] UpsertCustomerRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new { success = false, message = "Họ tên và Email là bắt buộc." });
            }

            Customer entity;

            if (request.Id.HasValue && request.Id.Value > 0)
            {
                // UPDATE
                entity = await _context.Customers.FindAsync(request.Id.Value);
                if (entity == null)
                    return NotFound(new { success = false, message = "Không tìm thấy khách hàng." });

                entity.FullName = request.FullName;
                entity.Email = request.Email;
                entity.PhoneNumber = request.PhoneNumber;
                entity.Address = request.Address;
                entity.UpdatedAt = DateTime.Now;
            }
            else
            {
                // CREATE
                entity = new Customer
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    Address = request.Address,
                    UserId = string.Empty, // nếu sau này liên kết với AspNetUsers thì cập nhật
                    CreatedAt = DateTime.Now
                };
                _context.Customers.Add(entity);
            }

            await _context.SaveChangesAsync();

            return Ok(new { success = true, id = entity.Id });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCustomer([FromBody] int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { success = false, message = "Không tìm thấy khách hàng." });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return Ok(new { success = true });
        }

        // ================== MODULE 2: TÀI KHOẢN KHÁCH HÀNG ==================

        /// <summary>
        /// Lấy danh sách account (AspNetUsers) + member level tính từ Orders
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAccounts(string? search)
        {
            var usersQuery = _userManager.Users;

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                usersQuery = usersQuery.Where(u =>
                    (u.UserName != null && u.UserName.ToLower().Contains(search)) ||
                    (u.Email != null && u.Email.ToLower().Contains(search)));
            }

            var users = await usersQuery.ToListAsync();

            // Lấy thống kê đơn hàng để tính LastLogin (thực tế là lần mua gần nhất) & MemberLevel
            var userIds = users.Select(u => u.Id).ToList();

            var orderStats = await _context.Orders
                .Where(o => userIds.Contains(o.UserId))
                .GroupBy(o => o.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    OrderCount = g.Count(),
                    LastOrder = g.Max(o => o.OrderDate)
                })
                .ToListAsync();

            var result = users.Select(u =>
            {
                var stat = orderStats.SingleOrDefault(x => x.UserId == u.Id);

                var status = (u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.Now)
                    ? "Khóa"
                    : "Hoạt động";

                var memberLevel = "Thường";
                if (stat?.OrderCount >= 5) memberLevel = "VIP";

                return new CustomerAccountViewModel
                {
                    UserId = u.Id,
                    UserName = u.UserName ?? "",
                    Email = u.Email ?? "",
                    Status = status,
                    LastLogin = stat?.LastOrder,  // hiển thị 'Đăng nhập cuối' ~ lần mua gần nhất
                    MemberLevel = memberLevel
                };
            }).ToList();

            return Ok(result);
        }

        public class CreateAccountRequest
        {
            public string UserName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { success = false, message = "Thiếu thông tin bắt buộc." });
            }

            var user = new IdentityUser
            {
                UserName = request.UserName,
                Email = request.Email,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                return BadRequest(new
                {
                    success = false,
                    message = string.Join(" ", createResult.Errors.Select(e => e.Description))
                });
            }

            // Nếu bạn có role "Customer" thì gán:
            // await _userManager.AddToRoleAsync(user, "Customer");

            return Ok(new { success = true, userId = user.Id });
        }

        public class UpdateAccountRequest
        {
            public string UserId { get; set; } = null!;
            public string? UserName { get; set; }
            public string? Email { get; set; }
            public string? Status { get; set; } // Hoạt động / Khóa
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAccount([FromBody] UpdateAccountRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
                return NotFound(new { success = false, message = "Không tìm thấy tài khoản." });

            if (!string.IsNullOrWhiteSpace(request.UserName))
                user.UserName = request.UserName;

            if (!string.IsNullOrWhiteSpace(request.Email))
                user.Email = request.Email;

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                if (request.Status == "Khóa")
                {
                    user.LockoutEnabled = true;
                    user.LockoutEnd = DateTimeOffset.MaxValue;
                }
                else
                {
                    user.LockoutEnd = null;
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    success = false,
                    message = string.Join(" ", result.Errors.Select(e => e.Description))
                });
            }

            return Ok(new { success = true });
        }

        public class DeleteAccountRequest
        {
            public string UserId { get; set; } = null!;
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
                return NotFound(new { success = false, message = "Không tìm thấy tài khoản." });

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    success = false,
                    message = string.Join(" ", result.Errors.Select(e => e.Description))
                });
            }

            return Ok(new { success = true });
        }
    }
}
