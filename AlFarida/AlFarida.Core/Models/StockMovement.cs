using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models
{
    public class StockMovement
    {
        public int MovementID { get; set; }
        public int ProductID { get; set; }
        public Product? Product { get; set; }
        public MovementType Type { get; set; }
        public int Quantity { get; set; }
        public string? Reference { get; set; }
        public int EmployeeID { get; set; }
        public Employee? Employee { get; set; }
        public DateTime MovementDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
    }
}
