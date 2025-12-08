using System;
using System.Diagnostics; // Cần thiết cho Activity

namespace FashionShop.Web.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
