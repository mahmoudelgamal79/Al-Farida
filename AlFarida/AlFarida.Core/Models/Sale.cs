using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models;

public class Sale
{
    public int SaleID { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int? CustomerID { get; set; }
    public Customer? Customer { get; set; }
    public int EmployeeID { get; set; }
    public Employee? Employee { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Remaining => TotalAmount - PaidAmount;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
    public SaleStatus Status { get; set; } = SaleStatus.Completed;
    public DateTime SaleDate { get; set; } = DateTime.Now;
    public string? Notes { get; set; }
    public List<SaleItem> Items { get; set; } = new();
}
