using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.BLL.Services;

public class ReportService
{
    private readonly AlFaridaDbContext _ctx = new();

    public async Task<List<Sale>> GetSalesReportAsync(DateTime from, DateTime to) =>
        await _ctx.Sales.Include(s => s.Items).Include(s => s.Customer)
            .Where(s => s.SaleDate.Date >= from.Date && s.SaleDate.Date <= to.Date)
            .OrderByDescending(s => s.SaleDate).ToListAsync();

    public async Task<List<Product>> GetInventoryReportAsync() =>
        await _ctx.Products.Include(p => p.Category)
            .Where(p => p.IsActive).OrderBy(p => p.NameAr).ToListAsync();

    public async Task<decimal> GetProfitAsync(DateTime from, DateTime to)
    {
        var items = await _ctx.SaleItems
            .Where(i => _ctx.Sales.Any(s => s.SaleID == i.SaleID &&
                        s.SaleDate.Date >= from.Date && s.SaleDate.Date <= to.Date))
            .ToListAsync();
        return items.Sum(i => i.Profit);
    }
}