using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
