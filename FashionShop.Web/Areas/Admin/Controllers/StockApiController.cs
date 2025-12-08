using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FashionShop.Web.Data;
using FashionShop.Web.Models;
using FashionShop.Web.Areas.Admin.Models.ViewModels.Stock;

namespace FashionShop.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous] // 👈 cho phép gọi API không cần đăng nhập
    public class StockApiController : ControllerBase
    {
        private readonly FashionShopDbContext _context;

        public StockApiController(FashionShopDbContext context)
        {
            _context = context;
        }

        // =============== PHIẾU NHẬP ===============
        [HttpPost]
        [HttpPost]
        // =============== PHIẾU NHẬP ===============
        [HttpPost]
        public async Task<IActionResult> Import([FromBody] StockImportRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
            {
                return BadRequest(new { success = false, message = "Dữ liệu phiếu nhập không hợp lệ." });
            }

            // TẠM THỜI không kiểm tra supplier, vì SupplierId = 1 đã có trong DB
            // Entity StockImport hiện có: Id, SupplierId, ImportDate, TotalAmount, Supplier, StockImportDetails
            var import = new StockImport
            {
                SupplierId = request.SupplierId,        // ví dụ: 1
                ImportDate = DateTime.Now,
                TotalAmount = 0                         // sẽ cộng dần phía dưới
            };

            // Khởi tạo list chi tiết
            import.StockImportDetails = new List<StockImportDetail>();

            foreach (var item in request.Items)
            {
                // Tìm biến thể sản phẩm
                var variant = await _context.ProductVariants
                    .SingleOrDefaultAsync(v => v.Id == item.ProductVariantId);

                if (variant == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = $"Không tìm thấy mã biến thể Id = {item.ProductVariantId}"
                    });
                }

                // Tổng tiền cho dòng này (không cần property TotalPrice trong entity)
                var lineTotal = item.Quantity * item.UnitPrice;

                // Cộng vào tổng phiếu nhập
                import.TotalAmount += lineTotal;

                // Cộng tồn kho cho biến thể
                variant.StockQuantity += item.Quantity;

                // Tạo chi tiết phiếu nhập
                var detail = new StockImportDetail
                {
                    // EF sẽ tự gắn StockImportId sau khi save vì mình truyền theo navigation
                    StockImport = import,
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };

                import.StockImportDetails.Add(detail);
            }

            _context.StockImports.Add(import);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, importId = import.Id });
        }



        // =============== PHIẾU XUẤT ===============
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Export([FromBody] StockExportRequest request)
        {
            if (!ModelState.IsValid || request.Items == null || !request.Items.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ hoặc chưa có sản phẩm."
                });
            }

            using var tran = await _context.Database.BeginTransactionAsync();
            try
            {
                var export = new StockExport
                {
                    ExportDate = DateTime.UtcNow,
                    CreatedBy = request.CreatedBy,
                    Note = request.Note,
                    TotalAmount = 0
                };

                _context.StockExports.Add(export);
                await _context.SaveChangesAsync();

                decimal total = 0;

                foreach (var item in request.Items)
                {
                    var variant = await _context.ProductVariants
                        .FirstOrDefaultAsync(v => v.Id == item.ProductVariantId);

                    if (variant == null)
                    {
                        throw new Exception($"Không tìm thấy biến thể sản phẩm Id = {item.ProductVariantId}");
                    }

                    if (variant.StockQuantity < item.Quantity)
                    {
                        throw new Exception(
                            $"Tồn kho không đủ cho sản phẩm Id = {item.ProductVariantId}. " +
                            $"Hiện có: {variant.StockQuantity}, yêu cầu: {item.Quantity}");
                    }

                    // Xuất kho
                    variant.StockQuantity -= item.Quantity;
                    _context.ProductVariants.Update(variant);

                    var lineTotal = item.Quantity * item.UnitPrice;
                    total += lineTotal;

                    var detail = new StockExportDetail
                    {
                        StockExportId = export.Id,
                        ProductVariantId = item.ProductVariantId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = lineTotal      // property này phải có trong entity StockExportDetail
                    };
                    _context.StockExportDetails.Add(detail);
                }

                export.TotalAmount = total;
                _context.StockExports.Update(export);

                await _context.SaveChangesAsync();
                await tran.CommitAsync();

                return Ok(new
                {
                    success = true,
                    id = export.Id
                });
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        // =============== CHI TIẾT PHIẾU NHẬP (JSON) ===============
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
                return NotFound(new { success = false, message = $"Không tìm thấy phiếu nhập Id = {id}" });
            }

            var data = new
            {
                id = import.Id,
                code = "PN-" + import.Id,
                type = "Import",
                date = import.ImportDate,                       // sẽ format bên JS
                partnerName = "Nhà cung cấp #" + import.SupplierId,
                totalAmount = import.TotalAmount,
                createdBy = "Admin",
                items = import.StockImportDetails.Select(d => new
                {
                    productVariantId = d.ProductVariantId,
                    productName = d.ProductVariant != null && d.ProductVariant.Product != null
                        ? d.ProductVariant.Product.Name
                        : "Sản phẩm #" + (d.ProductVariant?.ProductId ?? 0),
                    color = d.ProductVariant?.Color,
                    size = d.ProductVariant?.Size,
                    quantity = d.Quantity,
                    unitPrice = d.UnitPrice,
                    lineTotal = d.Quantity * d.UnitPrice
                }).ToList()
            };

            return Ok(new { success = true, data });
        }

        // =============== CHI TIẾT PHIẾU XUẤT (JSON) ===============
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
                return NotFound(new { success = false, message = $"Không tìm thấy phiếu xuất Id = {id}" });
            }

            var data = new
            {
                id = export.Id,
                code = "PX-" + export.Id,
                type = "Export",
                date = export.ExportDate,
                partnerName = "Kho tổng",
                totalAmount = export.TotalAmount,
                createdBy = export.CreatedBy ?? "Admin",
                items = export.StockExportDetails.Select(d => new
                {
                    productVariantId = d.ProductVariantId,
                    productName = d.ProductVariant != null && d.ProductVariant.Product != null
                        ? d.ProductVariant.Product.Name
                        : "Sản phẩm #" + (d.ProductVariant?.ProductId ?? 0),
                    color = d.ProductVariant?.Color,
                    size = d.ProductVariant?.Size,
                    quantity = d.Quantity,
                    unitPrice = d.UnitPrice,
                    lineTotal = d.LineTotal
                }).ToList()
            };

            return Ok(new { success = true, data });
        }


    }
}
