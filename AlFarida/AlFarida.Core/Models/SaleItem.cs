using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models;

public class SaleItem
{
    public int SaleItemID { get; set; }
    public int SaleID { get; set; }
    public Sale? Sale { get; set; }
    public int ProductID { get; set; }
    public Product? Product { get; set; }
    public string ProductNameAr { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;
    public decimal TotalCost => Quantity * CostPrice;
    public decimal Profit => TotalPrice - TotalCost;
}