using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FashionShop.Web.Models; // Đảm bảo namespace này khớp với Models của bạn

namespace FashionShop.Web.Data
{
    public class FashionShopDbContext : IdentityDbContext
    {
        public FashionShopDbContext(DbContextOptions<FashionShopDbContext> options)
            : base(options)
        {
        }

        // Các DbSet cho các bảng của bạn
        // Đảm bảo các Entity này được định nghĩa trong FashionShop.Web.Models
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<ProductVariant> ProductVariants { get; set; } = default!;
        public DbSet<ProductImage> ProductImages { get; set; } = default!;
        public DbSet<Customer> Customers { get; set; } = default!;
        public DbSet<Voucher> Vouchers { get; set; } = default!;
        public DbSet<Order> Orders { get; set; } = default!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = default!;
        public DbSet<VoucherUsage> VoucherUsages { get; set; } = default!;
        public DbSet<Supplier> Suppliers { get; set; } = default!;
        public DbSet<StockImport> StockImports { get; set; } = default!;
        public DbSet<StockExport> StockExports { get; set; } = default!;
        public DbSet<StockExportDetail> StockExportDetails { get; set; } = default!;
        public DbSet<StockImportDetail> StockImportDetails { get; set; } = default!;
        public DbSet<Payment> Payments { get; set; } = default!;
        public DbSet<Review> Reviews { get; set; } = default!;
        public DbSet<Wishlist> Wishlists { get; set; } = default!;
        public DbSet<Return> Returns { get; set; } = default!;
        public DbSet<Banner> Banners { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cấu hình cho bảng Category để tự tham chiếu và xử lý xóa
            builder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.ChildCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict); // Hoặc .OnDelete(DeleteBehavior.NoAction) tùy theo logic của bạn

            // Cấu hình độ chính xác cho thuộc tính Price của Banner
            builder.Entity<Banner>()
                .Property(b => b.Price)
                .HasPrecision(18, 2); // Ví dụ: 18 chữ số tổng cộng, 2 chữ số sau dấu thập phân

            // Cấu hình Unique Constraint cho ProductVariants
            builder.Entity<ProductVariant>()
                .HasIndex(pv => new { pv.ProductId, pv.Color, pv.Size })
                .IsUnique();

            // Cấu hình Unique Constraint cho VoucherUsages
            builder.Entity<VoucherUsage>()
                .HasIndex(vu => new { vu.VoucherId, vu.UserId, vu.OrderId })
                .IsUnique();

            // Cấu hình Unique Constraint cho Wishlists
            builder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();
        }
    }
}
