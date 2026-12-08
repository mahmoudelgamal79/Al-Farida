using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Repositories;

public class InventoryRepository : GenericRepository<StockMovement>
{
    public InventoryRepository(AlFaridaDbContext ctx) : base(ctx) { }

    public async Task<List<StockMovement>> GetByProductAsync(int productId) =>
        await _ctx.StockMovements.Include(m => m.Employee).Include(m => m.Product)
            .Where(m => m.ProductID == productId)
            .OrderByDescending(m => m.MovementDate).ToListAsync();

    public async Task<List<StockMovement>> GetAllWithDetailsAsync() =>
        await _ctx.StockMovements
            .Include(m => m.Employee)
            .Include(m => m.Product)
            .OrderByDescending(m => m.MovementDate)
            .ToListAsync();
}
