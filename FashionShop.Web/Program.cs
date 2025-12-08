using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FashionShop.Web.Data;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders; // Cần thiết cho PhysicalFileProvider
using System.IO; // Cần thiết cho Path.Combine

var builder = WebApplication.CreateBuilder(args);

// KẾT NỐI DATABASE
var connectionString = builder.Configuration.GetConnectionString("FashionShopDbConnection")
 ?? throw new InvalidOperationException("Connection string 'FashionShopDbConnection' not found.");

builder.Services.AddDbContext<FashionShopDbContext>(options =>
 options.UseSqlServer(connectionString));

// HIỂN THỊ LỖI CHI TIẾT KHI DEV
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// CẤU HÌNH IDENTITY + ROLE
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<FashionShopDbContext>()
.AddDefaultTokenProviders();

// CẤU HÌNH COOKIE ĐĂNG NHẬP (IDENTITY COOKIE)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Account/Login";
    options.AccessDeniedPath = "/Admin/Home/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// CẤU HÌNH ANTIFORGERY COOKIE
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Name = ".AspNetCore.Antiforgery";
});

// CHO PHÉP MVC + RAZOR PAGES
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// XỬ LÝ LỖI + REDIRECT
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// ⭐️ CẤU HÌNH MỚI: Cho phép phục vụ file tĩnh từ thư mục Areas (Areas/Admin/Content, Areas/Admin/Scripts)
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Areas")),
    RequestPath = "/Areas"
});

// Phục vụ file tĩnh mặc định từ wwwroot
app.UseStaticFiles();

app.UseRouting();

// QUAN TRỌNG: Thứ tự phải đúng
app.UseAuthentication();
app.UseAuthorization();

// ROUTE CHO ADMIN AREA
app.MapControllerRoute(
 name: "areas",
 pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

// ROUTE MẶC ĐỊNH
app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// SEED ADMIN USER
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await FashionShopDbInitializer.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error while seeding admin user.");
    }
}

app.Run();