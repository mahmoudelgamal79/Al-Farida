using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Repositories;

public class ReportRepository
{
    private readonly AlFaridaDbContext _ctx;
    public ReportRepository() { _ctx = new AlFaridaDbContext(); }

    public async Task<decimal> GetTotalSalesByDateAsync(DateTime date) =>
        await _ctx.Sales.Where(s => s.SaleDate.Date == date.Date)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0;

    public async Task<decimal> GetTotalDebtAsync() =>
        await _ctx.Customers.SumAsync(c => (decimal?)c.TotalDebt) ?? 0;
}