using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FashionShop.Web.Data;
using FashionShop.Web.Areas.Admin.Models.ViewModels.Stock;

namespace FashionShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous] // tạm thời không cần đăng nhập
    public class StockController : Controller
    {
        private readonly FashionShopDbContext _context;

        public StockController(FashionShopDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Trang danh sách phiếu xuất / nhập hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách phiếu nhập
            var importQuery = _context.StockImports
                .Select(x => new StockVoucherListItemViewModel
                {
                    Id = x.Id,
                    Code = "PN-" + x.Id,          // mã hiển thị, có thể đổi khi bạn có cột Code riêng
                    Type = "Import",
                    Date = x.ImportDate,
                    PartnerName = "Nhà cung cấp #" + x.SupplierId, // đơn giản, sau có navigation thì đổi lại
                    TotalAmount = x.TotalAmount,
                    CreatedBy = "Admin"           // nếu sau này có cột CreatedBy thì map từ DB
                });

            // Lấy danh sách phiếu xuất
            var exportQuery = _context.StockExports
                .Select(x => new StockVoucherListItemViewModel
                {
                    Id = x.Id,
                    Code = "PX-" + x.Id,
                    Type = "Export",
                    Date = x.ExportDate,
                    PartnerName = "Kho tổng",
                    TotalAmount = x.TotalAmount,
                    CreatedBy = x.CreatedBy ?? "Admin"
                });

            // Gộp 2 list lại, sắp xếp mới nhất lên đầu
            var model = await importQuery
                .Union(exportQuery)
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            // Index.cshtml: @model IEnumerable<StockVoucherListItemViewModel>
            return View(model);
        }

        /// <summary>
        /// Trang tạo phiếu nhập
        /// </summary>
        [HttpGet]
        public IActionResult Import()
        {
            return View();
        }

        /// <summary>
        /// Trang tạo phiếu xuất
        /// </summary>
        [HttpGet]
        public IActionResult Export()
        {
            return View();
        }
        /// <summary>
        /// Xem chi tiết phiếu nhập
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ImportDetail(int id)
        {
            var import = await _context.StockImports
                .Include(i => i.StockImportDetails)
                    .ThenInclude(d => d.ProductVariant)
                        .ThenInclude(v => v.Product)
                .SingleOrDefaultAsync(i => i.Id == id);

            if (import == null)
            {
                return NotFound();
            }

            var model = new StockVoucherDetailViewModel
            {
                Id = import.Id,
                Code = "PN-" + import.Id,
                Type = "Import",
                Date = import.ImportDate,
                PartnerName = "Nhà cung cấp #" + import.SupplierId,  // nếu có navigation Supplier thì sửa lại
                TotalAmount = import.TotalAmount,
                CreatedBy = "Admin"
            };

            foreach (var d in import.StockImportDetails)
            {
                model.Items.Add(new StockVoucherDetailItemViewModel
                {
                    ProductVariantId = d.ProductVariantId,
                    ProductName = d.ProductVariant?.Product?.Name
                                  ?? ("Sản phẩm #" + d.ProductVariant?.ProductId),
                    Color = d.ProductVariant?.Color,
                    Size = d.ProductVariant?.Size,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.Quantity * d.UnitPrice
                });
            }

            return View("Detail", model);
        }

        /// <summary>
        /// Xem chi tiết phiếu xuất
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ExportDetail(int id)
        {
            var export = await _context.StockExports
                .Include(e => e.StockExportDetails)
                    .ThenInclude(d => d.ProductVariant)
                        .ThenInclude(v => v.Product)
                .SingleOrDefaultAsync(e => e.Id == id);

            if (export == null)
            {
                return NotFound();
            }

            var model = new StockVoucherDetailViewModel
            {
                Id = export.Id,
                Code = "PX-" + export.Id,
                Type = "Export",
                Date = export.ExportDate,
                PartnerName = "Kho tổng",
                TotalAmount = export.TotalAmount,
                CreatedBy = export.CreatedBy ?? "Admin"
            };

            foreach (var d in export.StockExportDetails)
            {
                model.Items.Add(new StockVoucherDetailItemViewModel
                {
                    ProductVariantId = d.ProductVariantId,
                    ProductName = d.ProductVariant?.Product?.Name
                                  ?? ("Sản phẩm #" + d.ProductVariant?.ProductId),
                    Color = d.ProductVariant?.Color,
                    Size = d.ProductVariant?.Size,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.LineTotal   // cột này có sẵn trong DB
                });
            }

            return View("Detail", model);
        }

    }
}
