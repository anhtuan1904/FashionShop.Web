using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FashionShop.Web.Areas.Admin.Models.ViewModels.Stock
{
    public class StockImportRequest
    {
        [Required]
        public int SupplierId { get; set; }  // trong view đang gửi 1 cứng

        public string? CreatedBy { get; set; }
        public string? Note { get; set; }

        [Required]
        public List<StockItemRequest> Items { get; set; } = new();
    }
}
