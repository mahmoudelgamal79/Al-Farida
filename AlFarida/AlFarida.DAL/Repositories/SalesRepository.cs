using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Repositories;

public class SalesRepository : GenericRepository<Sale>
{
    public SalesRepository(AlFaridaDbContext ctx) : base(ctx) { }

    public async Task<Sale?> GetWithItemsAsync(int id) =>
        await _ctx.Sales.Include(s => s.Items).Include(s => s.Customer).Include(s => s.Employee)
            .FirstOrDefaultAsync(s => s.SaleID == id);

    public async Task<List<Sale>> GetByDateRangeAsync(DateTime from, DateTime to) =>
        await _ctx.Sales.Include(s => s.Items).Include(s => s.Customer)
            .Where(s => s.SaleDate.Date >= from.Date && s.SaleDate.Date <= to.Date)
            .OrderByDescending(s => s.SaleDate).ToListAsync();

    public Task<List<Sale>> GetTodayAsync() =>
        GetByDateRangeAsync(DateTime.Today, DateTime.Today);
}
