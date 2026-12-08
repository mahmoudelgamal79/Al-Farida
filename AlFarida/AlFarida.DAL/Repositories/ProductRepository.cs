using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Repositories;

public class ProductRepository : GenericRepository<Product>
{
    public ProductRepository(AlFaridaDbContext ctx) : base(ctx) { }

    public async Task<Product?> GetByBarcodeAsync(string barcode) =>
        await _ctx.Products.Include(p => p.Category).Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);

    public async Task<List<Product>> GetAllWithDetailsAsync() =>
        await _ctx.Products.Include(p => p.Category).Include(p => p.Supplier)
            .Where(p => p.IsActive).OrderBy(p => p.NameAr).ToListAsync();

    public async Task<List<Product>> GetLowStockAsync() =>
        await _ctx.Products
            .Where(p => p.CurrentStock <= p.MinStockLevel && p.IsActive)
            .OrderBy(p => p.CurrentStock).ToListAsync();
}