using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace FashionShop.Web.Data
{
    public static class FashionShopDbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            string adminEmail = "admin@gmail.com";
            string adminPassword = "Admin@123";

            // ✅ Tạo Role nếu chưa có
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            // ✅ Tìm user admin
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            // ✅ Nếu chưa có user → tạo mới
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, adminPassword);
            }

            // ✅ Kể cả user tồn tại rồi → vẫn kiểm tra role và thêm role nếu thiếu
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}
