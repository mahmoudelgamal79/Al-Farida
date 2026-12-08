using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models
{
    public class PurchaseOrder
    {
        public int PurchaseOrderID { get; set; }
        public int? SupplierID { get; set; }
        public Supplier? Supplier { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public List<PurchaseOrderItem> Items { get; set; } = new();
    }
}
