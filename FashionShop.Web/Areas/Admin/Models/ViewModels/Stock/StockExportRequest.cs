using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FashionShop.Web.Areas.Admin.Models.ViewModels.Stock
{
    public class StockExportRequest
    {
        public string? CreatedBy { get; set; }
        public string? Note { get; set; }

        [Required]
        public List<StockItemRequest> Items { get; set; } = new();
    }
}
