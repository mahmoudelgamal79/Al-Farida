using System;
using System.Collections.Generic;
using System.Linq;
using AlFarida.Core.DTOs;
using AlFarida.Core.Enums;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.BLL.Services;

/// <summary>
/// Aggregates all KPI values shown on the dashboard. Every property is
/// computed from a real DB query — no fake data, no hardcoded values.
/// Failures are tolerated: if a single query throws, that KPI stays at
/// its default (zero) but the rest of the dashboard still loads.
/// </summary>
public class DashboardService
{
    private readonly AlFaridaDbContext _ctx = new();

    public async Task<DashboardDTO> GetDashboardAsync()
    {
        var dto = new DashboardDTO();
        var today = DateTime.Today;
        var week = today.AddDays(-6);
        var monthStart = new DateTime(today.Year, today.Month, 1);

        // ── Today's sales ──────────────────────────────────────────
        try
        {
            var todaySales = await _ctx.Sales
                .Where(s => s.SaleDate.Date == today && s.Status != SaleStatus.Cancelled)
                .ToListAsync();
            dto.TodaySales = todaySales.Sum(s => s.TotalAmount);
            dto.TodayPaidAmount = todaySales.Sum(s => s.PaidAmount);
            dto.TodayInvoices = todaySales.Count;

            var todaySaleIds = todaySales.Select(s => s.SaleID).ToList();
            var todayItems = await _ctx.SaleItems
                .Where(i => todaySaleIds.Contains(i.SaleID))
                .ToListAsync();
            dto.TodayProfit = todayItems.Sum(i => i.Profit);
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"TodaySales query failed: {ex.Message}"); }

        // ── This month's sales ─────────────────────────────────────
        try
        {
            var monthSales = await _ctx.Sales
                .Where(s => s.SaleDate.Date >= monthStart && s.Status != SaleStatus.Cancelled)
                .ToListAsync();
            dto.MonthSales = monthSales.Sum(s => s.TotalAmount);
            dto.MonthInvoices = monthSales.Count;

            var monthSaleIds = monthSales.Select(s => s.SaleID).ToList();
            var monthItems = await _ctx.SaleItems
                .Where(i => monthSaleIds.Contains(i.SaleID))
                .ToListAsync();
            dto.MonthProfit = monthItems.Sum(i => i.Profit);
        }
        catch { }

        // ── Counts ─────────────────────────────────────────────────
        try { dto.CustomersCount = await _ctx.Customers.CountAsync(); } catch { }
        try { dto.ProductsCount = await _ctx.Products.CountAsync(p => p.IsActive); } catch { }
        try { dto.SuppliersCount = await _ctx.Suppliers.CountAsync(); } catch { }
        try { dto.EmployeesCount = await _ctx.Employees.CountAsync(e => e.IsActive); } catch { }

        // ── Debt + inventory value ─────────────────────────────────
        try { dto.TotalDebt = await _ctx.Customers.SumAsync(c => (decimal?)c.TotalDebt) ?? 0; } catch { }
        try
        {
            var products = await _ctx.Products.Where(p => p.IsActive).ToListAsync();
            dto.InventoryValue = products.Sum(p => p.CurrentStock * p.CostPrice);
            dto.InventoryRetailValue = products.Sum(p => p.CurrentStock * p.SalePrice);
            dto.LowStockCount = products.Count(p => p.CurrentStock <= p.MinStockLevel);
            dto.OutOfStockCount = products.Count(p => p.CurrentStock <= 0);
        }
        catch { }

        // ── Weekly sales chart (last 7 days) ──────────────────────
        try
        {
            var weeklySales = await _ctx.Sales
                .Include(s => s.Items)
                .Where(s => s.SaleDate >= week && s.SaleDate < today.AddDays(1)
                    && s.Status != SaleStatus.Cancelled)
                .ToListAsync();
            dto.WeeklySales = weeklySales
                .GroupBy(s => s.SaleDate.Date)
                .OrderBy(g => g.Key)
                .Select(g => new SaleChartPoint
                {
                    Label = g.Key.ToString("dd/MM"),
                    Value = g.Sum(s => EffectiveSaleTotal(s))
                })
                .ToList();
            // Fill in any missing days in the week so the chart shows all 7 days
            dto.WeeklySales = FillMissingDays(dto.WeeklySales, week, today);
        }
        catch { }

        // ── Sales by category (donut chart) ───────────────────────
        try
        {
            var monthStartDate = monthStart;
            var monthEndDate = today.AddDays(1);
            var monthSalesForChart = await _ctx.Sales
                .Where(s => s.SaleDate >= monthStartDate && s.SaleDate < monthEndDate
                    && s.Status != SaleStatus.Cancelled)
                .Select(s => s.SaleID)
                .ToListAsync();
            var monthItemsForChart = await _ctx.SaleItems
                .Include(i => i.Product)
                    .ThenInclude(p => p!.Category)
                .Where(i => monthSalesForChart.Contains(i.SaleID) && i.Quantity > 0)
                .ToListAsync();
            dto.SalesByCategory = monthItemsForChart
                .GroupBy(i => i.Product?.Category?.NameAr ?? "غير مصنّف")
                .Select(g => new CategorySalesPoint
                {
                    CategoryName = g.Key,
                    Total = g.Sum(i => i.TotalPrice),
                    ColorSeed = g.Key.GetHashCode()
                })
                .OrderByDescending(point => point.Total)
                .ToList();
        }
        catch { }

        // ── Top 5 products (by quantity sold in last 30 days) ────
        try
        {
            var last30 = DateTime.Today.AddDays(-30);
            dto.TopProducts = await (
                from si in _ctx.SaleItems
                join s in _ctx.Sales on si.SaleID equals s.SaleID
                where s.SaleDate >= last30 && s.Status != SaleStatus.Cancelled
                group si by si.ProductNameAr into g
                select new TopProductPoint
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.TotalPrice)
                }
            ).OrderByDescending(x => x.QuantitySold).Take(5).ToListAsync();
        }
        catch { }

        // ── Recent 10 sales ───────────────────────────────────────
        try
        {
            dto.RecentSales = await _ctx.Sales
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .Take(10)
                .Select(s => new RecentSaleRow
                {
                    InvoiceNumber = s.InvoiceNumber,
                    CustomerName = s.Customer != null ? s.Customer.FullNameAr : "نقدي",
                    TotalAmount = s.TotalAmount,
                    PaidAmount = s.PaidAmount,
                    Status = s.Status.ToString(),
                    SaleDate = s.SaleDate
                })
                .ToListAsync();
        }
        catch { }

        // ── Low stock products (10 most urgent) ───────────────────
        try
        {
            dto.LowStockProducts = await _ctx.Products
                .Where(p => p.IsActive && p.CurrentStock <= p.MinStockLevel)
                .OrderBy(p => p.CurrentStock)
                .Take(10)
                .Select(p => new LowStockRow
                {
                    Barcode = p.Barcode,
                    ProductName = p.NameAr,
                    CurrentStock = p.CurrentStock,
                    MinStockLevel = p.MinStockLevel
                })
                .ToListAsync();
        }
        catch { }

        return dto;
    }

    /// <summary>
    /// Ensures the weekly chart has 7 data points (one per day), even for
    /// days with zero sales, so the chart line always looks continuous.
    /// </summary>
    private static List<SaleChartPoint> FillMissingDays(
        List<SaleChartPoint> existing, DateTime from, DateTime to)
    {
        var result = new List<SaleChartPoint>();
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            var found = existing.FirstOrDefault(p => p.Label == d.ToString("dd/MM"));
            result.Add(found ?? new SaleChartPoint
            {
                Label = d.ToString("dd/MM"),
                Value = 0
            });
        }
        return result;
    }

    // Older records may have a zero header total even though their sale lines
    // were saved. Rebuild those chart values from the persisted item snapshots.
    private static decimal EffectiveSaleTotal(AlFarida.Core.Models.Sale sale)
    {
        if (sale.TotalAmount != 0 || sale.Items.Count == 0)
            return sale.TotalAmount;

        var subtotal = sale.Items.Sum(item => item.TotalPrice);
        return Math.Max(0, subtotal - sale.Discount);
    }
}
