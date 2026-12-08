using System;
using System.Collections.Generic;
using AlFarida.Core.Enums;

namespace AlFarida.Core.Models
{
    public class ActivityLog
    {
        public int LogID { get; set; }
        public int EmployeeID { get; set; }
        public Employee? Employee { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Details { get; set; }
        public DateTime LogDate { get; set; } = DateTime.Now;
    }
}
