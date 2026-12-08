using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models;

public class Customer
{
    public int CustomerID { get; set; }
    public string FullNameAr { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal TotalDebt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
