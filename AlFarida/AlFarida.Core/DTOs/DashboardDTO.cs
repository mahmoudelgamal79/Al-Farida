using System;
using System.Collections.Generic;

namespace AlFarida.Core.DTOs
{
    /// <summary>
    /// Data transfer object carrying all KPI values shown on the dashboard.
    /// Every property is populated by DashboardService from real DB queries
    /// so the dashboard never shows misleading zero values.
    /// </summary>
    public class DashboardDTO
    {
        // ── Today's KPIs ───────────────────────────────────────────────
        public decimal TodaySales { get; set; }
        public decimal TodayProfit { get; set; }
        public int TodayInvoices { get; set; }
        public decimal TodayPaidAmount { get; set; }

        // ── This-month KPIs ────────────────────────────────────────────
        public decimal MonthSales { get; set; }
        public decimal MonthProfit { get; set; }
        public int MonthInvoices { get; set; }

        // ── Cumulative KPIs ───────────────────────────────────────────
        public int CustomersCount { get; set; }
        public int ProductsCount { get; set; }
        public int SuppliersCount { get; set; }
        public int EmployeesCount { get; set; }
        public decimal TotalDebt { get; set; }
        public decimal InventoryValue { get; set; }     // sum(stock × cost)
        public decimal InventoryRetailValue { get; set; } // sum(stock × sale price)
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }

        // ── Charts ────────────────────────────────────────────────────
        public List<SaleChartPoint> WeeklySales { get; set; } = new();
        public List<CategorySalesPoint> SalesByCategory { get; set; } = new();
        public List<TopProductPoint> TopProducts { get; set; } = new();
        public List<RecentSaleRow> RecentSales { get; set; } = new();
        public List<LowStockRow> LowStockProducts { get; set; } = new();
    }

    public class SaleChartPoint
    {
        public string Label { get; set; } = "";
        public decimal Value { get; set; }
    }

    public class CategorySalesPoint
    {
        public string CategoryName { get; set; } = "";
        public decimal Total { get; set; }
        public int ColorSeed { get; set; }    // for stable color assignment
    }

    public class TopProductPoint
    {
        public string ProductName { get; set; } = "";
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class RecentSaleRow
    {
        public string InvoiceNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string Status { get; set; } = "";
        public DateTime SaleDate { get; set; }
    }

    public class LowStockRow
    {
        public string Barcode { get; set; } = "";
        public string ProductName { get; set; } = "";
        public int CurrentStock { get; set; }
        public int MinStockLevel { get; set; }
        public int Deficit => Math.Max(0, MinStockLevel - CurrentStock);
    }
}
