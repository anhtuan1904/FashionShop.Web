namespace FashionShop.Web.Areas.Admin.Models.ViewModels.Stock
{
    public class StockVoucherListItemViewModel
    {
        public int Id { get; set; }              // Id phiếu
        public string Code { get; set; }         // Mã phiếu (nếu chưa có thì dùng "PN-0001", "PX-0001" hoặc Id)
        public string Type { get; set; }         // "Import" hoặc "Export"
        public DateTime Date { get; set; }       // Ngày nhập / xuất
        public string PartnerName { get; set; }  // Nhà cung cấp hoặc "Kho tổng"
        public decimal TotalAmount { get; set; }
        public string CreatedBy { get; set; }    // Người tạo (nếu chưa có thì để "Admin")
    }
}
