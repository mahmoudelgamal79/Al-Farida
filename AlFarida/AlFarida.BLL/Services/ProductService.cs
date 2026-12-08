using AlFarida.Core.Interfaces;
using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using AlFarida.DAL.Repositories;

namespace AlFarida.BLL.Services;

public class ProductService : IProductService
{
    private readonly AlFaridaDbContext _ctx = new();
    private readonly ProductRepository _repo;

    public ProductService() => _repo = new ProductRepository(_ctx);

    public Task<List<Product>> GetAllProductsAsync() => _repo.GetAllWithDetailsAsync();
    public Task<Product?> GetByBarcodeAsync(string b) => _repo.GetByBarcodeAsync(b);
    public Task<List<Product>> GetLowStockAsync() => _repo.GetLowStockAsync();

    public async Task AddProductAsync(Product p) => await _repo.AddAsync(p);
    public async Task UpdateProductAsync(Product p) => await _repo.UpdateAsync(p);

    public async Task DeleteProductAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p == null) return;
        p.IsActive = false;
        await _repo.UpdateAsync(p);
    }

    public async Task UpdateStockAsync(int productId, int quantity)
    {
        var p = await _repo.GetByIdAsync(productId);
        if (p == null) return;
        p.CurrentStock -= quantity;
        await _repo.UpdateAsync(p);
    }
}