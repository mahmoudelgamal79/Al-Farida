using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models
{
    public class Supplier
    {
        public int SupplierID { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
