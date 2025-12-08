using System;
using System.Collections.Generic;

namespace FashionShop.Web.Areas.Admin.Models.ViewModels.Stock
{
    public class StockVoucherDetailItemViewModel
    {
        public int ProductVariantId { get; set; }
        public string ProductName { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class StockVoucherDetailViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; }        // PN-xxx / PX-xxx
        public string Type { get; set; }        // "Import" hoặc "Export"
        public DateTime Date { get; set; }
        public string PartnerName { get; set; } // Nhà cung cấp / Kho tổng
        public decimal TotalAmount { get; set; }
        public string CreatedBy { get; set; }

        public List<StockVoucherDetailItemViewModel> Items { get; set; } = new();
    }
}
