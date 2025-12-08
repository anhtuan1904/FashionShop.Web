using System;
using System.Collections.Generic;

namespace FashionShop.Web.Models
{
    // ViewModels và DTOs
    // =====================================================================

    // ViewModel cho danh mục chính (NỮ, NAM, TRẺ EM, TRẺ SƠ SINH)
    public class CategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        // Danh sách các banner cho carousel chính trên trang chủ
        public List<BannerViewModel> MainCarouselBanners { get; set; } = new List<BannerViewModel>();
        public List<SubCategoryViewModel> SubCategories { get; set; } = new List<SubCategoryViewModel>();
    }

    // ViewModel cho một banner cụ thể (dùng trong MainCarouselBanners)
    public class BannerViewModel
    {
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? ImagePath { get; set; }
        public string? CallToActionText { get; set; }
        public string? CallToActionUrl { get; set; }
        public bool IsNewArrival { get; set; }
        public int SortOrder { get; set; }
    }

    // ViewModel cho các danh mục con cấp 1 (ví dụ: ĐỒ MẶC NGOÀI, QUẦN)
    public class SubCategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? IconUrl { get; set; }
        public List<ChildCategoryViewModel> ChildCategories { get; set; } = new List<ChildCategoryViewModel>();
        // ⭐ FIX 1: Khôi phục thuộc tính Products để khớp với logic Controller
        public List<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
    }

    // ViewModel mới cho các danh mục con cấp 2 (ví dụ: Áo Choàng Dáng Dài, Áo Down)
    public class ChildCategoryViewModel
    {
        public int Id { get; set; } // ID của mục con cấp 2
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; } // Ảnh cho mục con cấp 2 (có thể là IconUrl từ Category entity)
    }

    // ViewModel cho các sản phẩm
    public class ProductViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        // ⭐ FIX 2: Đổi tên thuộc tính để khớp với logic Controller và Frontend
        public string? Image { get; set; } = string.Empty; // Trước đây là ImageUrl
        public string? Link { get; set; } = string.Empty; // Trước đây là ProductLink
    }

    // DTO cho API GetCategories
    public class CategoryDto
    {
        public string Id { get; set; } = string.Empty; // Slug của danh mục chính (nu, nam, tre-em, tre-so-sinh)
        public string Name { get; set; } = string.Empty;
        public string? BannerImageUrl { get; set; } // Đường dẫn ảnh banner (nếu có)
        public List<MainCategoryItemDto> MainCategories { get; set; } = new List<MainCategoryItemDto>();
    }

    public class MainCategoryItemDto
    {
        public string Id { get; set; } = string.Empty; // Slug của danh mục con (NuDoMacNgoai, NamQuan, v.v.)
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; } // URL Icon
    }

    // DTO cho API GetSubCategoryDetail
    public class SubCategoryDetailDto
    {
        public string Title { get; set; } = string.Empty;
        public List<SubCategoryItemDto> Items { get; set; } = new List<SubCategoryItemDto>();
    }

    public class SubCategoryItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Image { get; set; } // URL hình ảnh sản phẩm
        public string? Link { get; set; } // URL liên kết sản phẩm
    }

    // DTO cho API GetFullMegaMenuContent
    public class FullMegaMenuContentDto
    {
        public List<MegaMenuColumnData> Columns { get; set; } = new List<MegaMenuColumnData>();
    }

    public class MegaMenuColumnData
    {
        public string Header { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public List<MegaMenuLinkItem> Items { get; set; } = new List<MegaMenuLinkItem>();
    }

    public class MegaMenuLinkItem
    {
        public string Name { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}