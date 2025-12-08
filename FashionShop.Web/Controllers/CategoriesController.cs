using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FashionShop.Web.Models;
using FashionShop.Web.Data;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace FashionShop.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryApi : ControllerBase
    {
        private readonly FashionShopDbContext _context;

        public CategoryApi(FashionShopDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetMegaMenuData")]
        public async Task<ActionResult<CategoryViewModel>> GetMegaMenuData([FromQuery] string categorySlug)
        {
            if (string.IsNullOrEmpty(categorySlug))
            {
                return BadRequest("Category slug cannot be empty.");
            }

            // 1. Nạp Danh mục cha và Danh mục con cấp 1 & 2
            var parentCategory = await _context.Categories
                // Lọc và sắp xếp danh mục con cấp 1
                .Include(c => c.ChildCategories.Where(sc => sc.IsActive).OrderBy(sc => sc.DisplayOrder))
                    // Tiếp tục nạp và lọc danh mục con cấp 2
                    .ThenInclude(sc => sc.ChildCategories.Where(cc => cc.IsActive).OrderBy(cc => cc.DisplayOrder))

                // ⭐ FIX LỖI 500: Sử dụng AsSplitQuery()
                .AsSplitQuery()

                // Tìm danh mục cha đang hoạt động
                .FirstOrDefaultAsync(c => c.Slug == categorySlug && c.ParentCategoryId == null && c.IsActive);

            if (parentCategory == null)
            {
                return NotFound($"Category with slug '{categorySlug}' not found.");
            }

            // 2. Lấy dữ liệu Banner
            var mainCarouselBanners = await _context.Banners
                .Where(b => b.CategoryName == parentCategory.Name && b.IsActive)
                .OrderBy(b => b.SortOrder)
                .Select(b => new BannerViewModel
                {
                    Title = b.Title,
                    Subtitle = b.Subtitle,
                    Description = b.Description,
                    Price = b.Price,
                    ImagePath = b.ImagePath,
                    CallToActionText = b.CallToActionText,
                    CallToActionUrl = b.CallToActionUrl,
                    IsNewArrival = b.IsNewArrival,
                    SortOrder = b.SortOrder
                })
                .ToListAsync();

            // 3. Map dữ liệu danh mục con và nạp Sản phẩm nếu cần
            var subCategoriesData = new List<SubCategoryViewModel>();

            // Logic lặp để nạp Sản phẩm trực tiếp từ DB
            foreach (var subCategoryLevel1 in parentCategory.ChildCategories.OrderBy(c => c.DisplayOrder))
            {
                // 3a. Map Danh mục con cấp 2
                var childCategoriesLevel2 = subCategoryLevel1.ChildCategories
                    .Select(childCategoryLevel2 => new ChildCategoryViewModel
                    {
                        Id = childCategoryLevel2.Id,
                        Name = childCategoryLevel2.Name,
                        Slug = childCategoryLevel2.Slug,
                        ImageUrl = childCategoryLevel2.IconUrl
                    }).ToList();

                var productsData = new List<ProductViewModel>();

                // 3b. Logic nạp Sản phẩm trực tiếp nếu không có Danh mục con cấp 2
                if (!childCategoriesLevel2.Any())
                {
                    productsData = await _context.Products
                        .Where(p => p.CategoryId == subCategoryLevel1.Id && p.IsActive)
                        .OrderByDescending(p => p.Id)
                        .Take(8)
                        .Select(p => new ProductViewModel
                        {
                            Name = p.Name,
                            Slug = p.Slug,
                            Image = p.ImageUrl, // Đã khớp với View Model ProductViewModel.Image
                            Link = p.ProductLink // Đã khớp với View Model ProductViewModel.Link
                        })
                        .ToListAsync();
                }

                // 3c. Tạo SubCategoryViewModel
                var subViewModel = new SubCategoryViewModel
                {
                    Id = subCategoryLevel1.Id,
                    Name = subCategoryLevel1.Name,
                    Slug = subCategoryLevel1.Slug,
                    IconUrl = subCategoryLevel1.IconUrl,
                    ChildCategories = childCategoriesLevel2,
                    Products = productsData                  // Đã khớp với View Model SubCategoryViewModel.Products
                };

                subCategoriesData.Add(subViewModel);
            }

            // 4. Kết hợp và trả về CategoryViewModel
            var categoryViewModel = new CategoryViewModel
            {
                Id = parentCategory.Id,
                Name = parentCategory.Name,
                Slug = parentCategory.Slug,
                MainCarouselBanners = mainCarouselBanners,
                SubCategories = subCategoriesData
            };

            return Ok(categoryViewModel);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            var topLevelCategories = await _context.Categories
                .Where(c => c.ParentCategoryId == null && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new CategoryDto
                {
                    Id = c.Slug,
                    Name = c.Name,
                    BannerImageUrl = c.BannerImageUrl,
                    MainCategories = _context.Categories
                        .Where(sub => sub.ParentCategoryId == c.Id && sub.IsActive)
                        .OrderBy(sub => sub.DisplayOrder)
                        .Select(sub => new MainCategoryItemDto
                        {
                            Id = sub.Slug,
                            Name = sub.Name,
                            Icon = sub.IconUrl
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(topLevelCategories);
        }

        [HttpGet("{categorySlug}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(string categorySlug)
        {
            var category = await _context.Categories
                .Where(c => c.Slug == categorySlug && c.ParentCategoryId == null && c.IsActive)
                .Select(c => new CategoryDto
                {
                    Id = c.Slug,
                    Name = c.Name,
                    BannerImageUrl = c.BannerImageUrl,
                    MainCategories = _context.Categories
                        .Where(sub => sub.ParentCategoryId == c.Id && sub.IsActive)
                        .OrderBy(sub => sub.DisplayOrder)
                        .Select(sub => new MainCategoryItemDto
                        {
                            Id = sub.Slug,
                            Name = sub.Name,
                            Icon = sub.IconUrl
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpGet("{categorySlug}/subcategories/{subCategorySlug}")]
        public async Task<ActionResult<SubCategoryDetailDto>> GetSubCategoryDetail(string categorySlug, string subCategorySlug)
        {
            var subCategory = await _context.Categories
                .Where(c => c.Slug == subCategorySlug && c.IsActive)
                .FirstOrDefaultAsync();

            if (subCategory == null)
            {
                return NotFound();
            }

            var products = await _context.Products
                .Where(p => p.CategoryId == subCategory.Id)
                .Select(p => new SubCategoryItemDto
                {
                    Name = p.Name,
                    Image = p.ImageUrl,
                    Link = p.ProductLink
                })
                .ToListAsync();

            var subCategoryDetail = new SubCategoryDetailDto
            {
                Title = subCategory.Name,
                Items = products
            };

            return Ok(subCategoryDetail);
        }

        [HttpGet("{categorySlug}/full-mega-menu")]
        public async Task<ActionResult<FullMegaMenuContentDto>> GetFullMegaMenuContent(string categorySlug)
        {
            var topCategory = await _context.Categories
                .Where(c => c.Slug == categorySlug && c.ParentCategoryId == null && c.IsActive)
                .FirstOrDefaultAsync();

            if (topCategory == null)
            {
                return NotFound();
            }

            var fullMenuContent = new FullMegaMenuContentDto
            {
                Columns = new List<MegaMenuColumnData>()
            };

            var firstLevelSubCategories = await _context.Categories
                .Where(sub => sub.ParentCategoryId == topCategory.Id && sub.IsActive)
                .OrderBy(sub => sub.DisplayOrder)
                .ToListAsync();

            foreach (var firstLevelSubCategory in firstLevelSubCategories)
            {
                var columnData = new MegaMenuColumnData
                {
                    Header = firstLevelSubCategory.Name,
                    Slug = firstLevelSubCategory.Slug,
                    Items = new List<MegaMenuLinkItem>()
                };

                var products = await _context.Products
                    .Where(p => p.CategoryId == firstLevelSubCategory.Id && p.IsActive)
                    .OrderBy(p => p.Name)
                    .Select(p => new MegaMenuLinkItem
                    {
                        Name = p.Name,
                        Link = p.ProductLink,
                        ImageUrl = p.ImageUrl
                    })
                    .ToListAsync();

                columnData.Items.AddRange(products);

                if (!columnData.Items.Any(item => item.Name.StartsWith("Tất Cả") && item.Link == $"/{topCategory.Slug}/{firstLevelSubCategory.Slug}"))
                {
                    columnData.Items.Add(new MegaMenuLinkItem
                    {
                        Name = $"Tất Cả {firstLevelSubCategory.Name}",
                        Link = $"/{topCategory.Slug}/{firstLevelSubCategory.Slug}",
                        ImageUrl = null
                    });
                }

                fullMenuContent.Columns.Add(columnData);
            }

            return Ok(fullMenuContent);
        }
    }
}