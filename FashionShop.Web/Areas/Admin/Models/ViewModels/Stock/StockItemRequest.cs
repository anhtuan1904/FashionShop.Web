using System.ComponentModel.DataAnnotations;

namespace FashionShop.Web.Areas.Admin.Models.ViewModels.Stock
{
    public class StockItemRequest
    {
        [Required]
        public int ProductVariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}
