using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FashionShop.Web.Data;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System.IO;
using Microsoft.AspNetCore.Authentication;
using System;
using FashionShop.Web.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using FashionShop.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// KẾT NỐI DATABASE
var connectionString = builder.Configuration.GetConnectionString("FashionShopDbConnection")
    ?? throw new InvalidOperationException("Connection string 'FashionShopDbConnection' not found.");

builder.Services.AddDbContext<FashionShopDbContext>(options =>
    options.UseSqlServer(connectionString));

// HIỂN THỊ LỖI
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// CẤU HÌNH IDENTITY
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<FashionShopDbContext>()
.AddDefaultTokenProviders();

// ĐĂNG KÝ EMAIL SERVICE
builder.Services.AddTransient<IEmailSender, EmailSender>();

// COOKIE ĐĂNG NHẬP CHO ADMIN (Identity)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Account/Login";
    options.AccessDeniedPath = "/Admin/Home/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});


//
// ⭐⭐⭐ CHỈ SỬA ĐÚNG ĐOẠN NÀY — KHÔNG XOÁ CODE CỦA BẠN ⭐⭐⭐
//

// COOKIE CHO KHÁCH HÀNG (CLIENT)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "ClientAuthScheme";   // ⭐ quan trọng
    options.DefaultChallengeScheme = "ClientAuthScheme";      // ⭐ quan trọng
})
.AddCookie("ClientAuthScheme", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.Name = "FashionShop.ClientAuth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});


//
// ⭐⭐⭐ HẾT PHẦN SỬA — TỪ ĐÂY TRỞ XUỐNG GIỮ NGUYÊN Y NHƯ CODE CỦA BẠN ⭐⭐⭐
//

// ANTIFORGERY
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Name = ".AspNetCore.Antiforgery";
});

// MVC + RAZOR
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// ERRORS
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

// STATIC FILES (Areas)
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Areas")),
    RequestPath = "/Areas"
});

// STATIC DEFAULT
app.UseStaticFiles();

app.UseRouting();

// AUTH
app.UseAuthentication();
app.UseAuthorization();

// ROUTE ADMIN AREA
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

// ROUTE DEFAULT
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.MapRazorPages();

// SEED
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // seeding nếu có
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error while seeding admin user.");
    }
}

app.Run();
