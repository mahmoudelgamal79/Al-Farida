using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models;

public class Product
{
    public int ProductID { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public int? CategoryID { get; set; }
    public Category? Category { get; set; }
    public int? SupplierID { get; set; }
    public Supplier? Supplier { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public int CurrentStock { get; set; }
    public int MinStockLevel { get; set; } = 5;
    public string? Unit { get; set; }
    public bool IsActive { get; set; } = true;

    public bool IsLowStock => CurrentStock <= MinStockLevel;
    public decimal ProfitMargin => SalePrice > 0
        ? Math.Round((SalePrice - CostPrice) / SalePrice * 100, 1)
        : 0;
}