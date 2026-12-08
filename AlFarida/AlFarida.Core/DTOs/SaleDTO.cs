using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlFarida.Core.DTOs
{
    public class SaleDTO
    {
        public int SaleID { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Remaining { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
    }
}
