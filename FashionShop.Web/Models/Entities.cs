using System.Collections.Generic;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FashionShop.Web.Models
{
    // =====================================================================
    // ĐỊNH NGHĨA CÁC ENTITY CƠ SỞ DỮ LIỆU TẠY ĐÂY
    // Đảm bảo các entity này chỉ được định nghĩa MỘT LẦN trong toàn bộ dự án của bạn.
    // =====================================================================

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int? ParentCategoryId { get; set; }
        public string? IconUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? BannerImageUrl { get; set; } // Đường dẫn ảnh banner cho danh mục chính

        // Thuộc tính điều hướng cho quan hệ tự tham chiếu (danh mục cha)
        public Category? ParentCategory { get; set; }

        // THAY ĐỔI TẠI ĐÂY: Đổi tên từ SubCategories thành ChildCategories
        // Thuộc tính điều hướng cho các danh mục con (cấp thấp hơn)
        // Entity Framework Core sẽ sử dụng thuộc tính này để tải các danh mục con
        public ICollection<Category>? ChildCategories { get; set; }
    }

    public class Banner
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string? CallToActionText { get; set; }
        public string? CallToActionUrl { get; set; }
        public bool IsNewArrival { get; set; }
        public string CategoryName { get; set; } = string.Empty; // Liên kết với tên danh mục (ví dụ: "NỮ", "NAM")
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty; // Khởi tạo để tránh null

        [Required]
        [StringLength(255)]
        public string Slug { get; set; } = string.Empty; // Khởi tạo để tránh null

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OriginalPrice { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; } = default!; // Navigation property, khởi tạo để tránh null

        [StringLength(100)]
        public string? Brand { get; set; }

        public string? ImageUrl { get; set; } // Đường dẫn ảnh sản phẩm
        public string? ProductLink { get; set; } // Đường dẫn liên kết sản phẩm (nếu có)

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<ProductVariant>? ProductVariants { get; set; }
        public ICollection<ProductImage>? ProductImages { get; set; }
        public ICollection<Review>? Reviews { get; set; }
        public ICollection<Wishlist>? Wishlists { get; set; }
    }

    public class ProductVariant
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public Product Product { get; set; } = default!;
    }

    public class ProductImage
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public Product Product { get; set; } = default!;
    }

    public class Customer
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; // Liên kết với IdentityUser Id
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class Voucher
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // e.g., "percentage", "fixed"
        [Column(TypeName = "decimal(18,2)")]
        public decimal Value { get; set; }
        public int Quantity { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; // Liên kết với IdentityUser Id
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty; // e.g., "Pending", "Processing", "Completed"
        public string ShippingAddress { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime? CompletedAt { get; set; }
        public ICollection<OrderDetail>? OrderDetails { get; set; }
        public ICollection<VoucherUsage>? VoucherUsages { get; set; }
    }

    public class OrderDetail
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        public Order Order { get; set; } = default!;
        public Product Product { get; set; } = default!;
    }

    public class VoucherUsage
    {
        [Key]
        public int Id { get; set; }
        public int VoucherId { get; set; }
        public string UserId { get; set; } = string.Empty; // Liên kết với IdentityUser Id
        public int OrderId { get; set; }
        public DateTime UsageDate { get; set; } = DateTime.UtcNow;
        public Voucher Voucher { get; set; } = default!;
        public Order Order { get; set; } = default!;
    }

    public class Supplier
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    public class StockImport
    {
        [Key]
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public DateTime ImportDate { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public Supplier Supplier { get; set; } = default!;
        public ICollection<StockImportDetail>? StockImportDetails { get; set; }
    }

    public class StockImportDetail
    {
        [Key]
        public int Id { get; set; }
        public int StockImportId { get; set; }
        public int ProductVariantId { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        public StockImport StockImport { get; set; } = default!;
        public ProductVariant ProductVariant { get; set; } = default!;
    }
    public class StockExport
    {
        [Key]
        public int Id { get; set; }

        public DateTime ExportDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string? CreatedBy { get; set; }
        public string? Note { get; set; }

        public ICollection<StockExportDetail>? StockExportDetails { get; set; }
    }

    public class StockExportDetail
    {
        [Key]
        public int Id { get; set; }

        public int StockExportId { get; set; }
        public int ProductVariantId { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        public StockExport StockExport { get; set; } = default!;
        public ProductVariant ProductVariant { get; set; } = default!;
    }

    public class Payment
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Method { get; set; } = string.Empty; // e.g., "Cash", "Credit Card", "Bank Transfer"
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = string.Empty; // e.g., "Pending", "Completed", "Failed"
        public Order Order { get; set; } = default!;
    }

    public class Review
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string UserId { get; set; } = string.Empty; // Liên kết với IdentityUser Id
        public int Rating { get; set; } // 1-5 stars
        public string? Comment { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;
        public Product Product { get; set; } = default!;
    }

    public class Wishlist
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; // Liên kết với IdentityUser Id
        public int ProductId { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
        public Product Product { get; set; } = default!;
    }

    public class Return
    {
        [Key]
        public int Id { get; set; }
        public int OrderDetailId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = string.Empty; // e.g., "Pending", "Approved", "Rejected"
        public OrderDetail OrderDetail { get; set; } = default!;
    }
}
