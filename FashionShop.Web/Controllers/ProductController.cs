using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System; // Thêm để sử dụng Exception

// Chỉ sử dụng các namespace chứa các Models và DbContext đã được định nghĩa
// ở các file riêng biệt và duy nhất trong dự án của bạn.
using FashionShop.Web.Models; // Chứa các ViewModel và DTO, và các Entity nếu bạn định nghĩa chúng ở đây
using FashionShop.Web.Data;    // Chứa FashionShopDbContext

namespace FashionShop.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly FashionShopDbContext _context; // Inject DbContext của bạn

        // Constructor để inject FashionShopDbContext
        public ProductController(FashionShopDbContext context)
        {
            _context = context;
        }

        // Action mặc định cho ProductController
        public IActionResult Index()
        {
            return View();
        }

        // NEW: Action này sẽ xử lý yêu cầu GET đến /Product/ProductList?categoryId=...
        // và trả về trang ProductList.cshtml
        public IActionResult ProductList(int categoryId)
        {
            // Bạn có thể truyền categoryId vào ViewData hoặc ViewModel nếu cần thiết
            // cho logic hiển thị ban đầu của ProductList.cshtml,
            // nhưng ProductList.js sẽ tự gọi API để tải dữ liệu.
            ViewData["CategoryId"] = categoryId; // Tùy chọn: truyền ID vào View
            return View(); // MVC sẽ tìm Views/Product/ProductList.cshtml
        }

        [HttpGet("GetProductsByCategoryId")]
        // Action này sẽ lấy tất cả sản phẩm thuộc một categoryId cụ thể
        // và tất cả sản phẩm thuộc các danh mục con của nó.
        public async Task<JsonResult> GetProductsByCategoryId(int categoryId)
        {
            try
            {
                // Bước 1: Tìm tất cả các CategoryId con (bao gồm cả CategoryId hiện tại)
                // Sử dụng CTE đệ quy để lấy tất cả các danh mục con từ categoryId đã cho.
                // Cú pháp SQL Server cho CTE đệ quy.
                var descendantCategoryIds = await _context.Categories
                    .FromSqlRaw($@"
                        WITH CategoryHierarchy AS (
                            -- Anchor member: Bắt đầu với categoryId được cung cấp
                            SELECT Id
                            FROM Categories
                            WHERE Id = {{0}}

                            UNION ALL

                            -- Recursive member: Tìm các danh mục con của các danh mục trong hệ thống phân cấp
                            SELECT c.Id
                            FROM Categories c
                            INNER JOIN CategoryHierarchy ch ON c.ParentCategoryId = ch.Id
                        )
                        SELECT Id FROM CategoryHierarchy;", categoryId)
                    .Select(c => c.Id) // Đã sửa từ CategoryId thành Id để khớp với entity Category
                    .ToListAsync();

                // Bước 2: Lấy sản phẩm dựa trên danh sách các CategoryId tìm được
                // Chỉ chọn các trường cần thiết để giảm tải dữ liệu truyền về frontend.
                var products = await _context.Products
                    .Where(p => descendantCategoryIds.Contains(p.CategoryId))
                    .Select(p => new
                    {
                        id = p.Id, // Đã sửa từ ProductId thành Id để khớp với entity Product
                        name = p.Name, // Đã sửa từ ProductName thành Name
                        price = p.Price,
                        imageUrl = p.ImageUrl
                    })
                    .ToListAsync();

                // Trả về dữ liệu sản phẩm dưới dạng JSON.
                return Json(products);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi để dễ dàng debug trong môi trường phát triển
                // Trong môi trường production, bạn có thể sử dụng một hệ thống logging chuyên nghiệp hơn.
                Console.WriteLine($"Lỗi khi lấy sản phẩm theo danh mục: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Trả về lỗi 500 nếu có vấn đề xảy ra
                // Bạn có thể tùy chỉnh thông báo lỗi cho người dùng.
                return Json(new { error = "Có lỗi xảy ra khi tải sản phẩm. Vui lòng thử lại sau." });
            }
        }

        // NEW: Action này sẽ lấy thông tin danh mục và các danh mục cha
        // ProductList.js gọi API này để cập nhật header và sub-navigation
        [HttpGet("GetCategoryHierarchy")]
        public async Task<JsonResult> GetCategoryHierarchy(int categoryId)
        {
            try
            {
                var categoryHierarchy = new List<object>();
                var currentCategory = await _context.Categories.FindAsync(categoryId);

                if (currentCategory != null)
                {
                    // Thêm danh mục hiện tại vào đầu danh sách
                    categoryHierarchy.Insert(0, new { categoryId = currentCategory.Id, categoryName = currentCategory.Name });

                    // Duyệt ngược lên các danh mục cha
                    var parentId = currentCategory.ParentCategoryId;
                    while (parentId.HasValue)
                    {
                        var parentCategory = await _context.Categories.FindAsync(parentId.Value);
                        if (parentCategory != null)
                        {
                            categoryHierarchy.Insert(0, new { categoryId = parentCategory.Id, categoryName = parentCategory.Name });
                            parentId = parentCategory.ParentCategoryId;
                        }
                        else
                        {
                            parentId = null; // Dừng nếu không tìm thấy cha
                        }
                    }
                }

                return Json(categoryHierarchy);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy phân cấp danh mục: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return Json(new { error = "Có lỗi xảy ra khi tải thông tin danh mục." });
            }
        }
    }
}
