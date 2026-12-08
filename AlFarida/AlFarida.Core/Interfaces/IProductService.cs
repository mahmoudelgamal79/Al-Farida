using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlFarida.Core.Models;

namespace AlFarida.Core.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetByBarcodeAsync(string barcode);
        Task<List<Product>> GetLowStockAsync();
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task UpdateStockAsync(int productId, int quantity);
    }
}
