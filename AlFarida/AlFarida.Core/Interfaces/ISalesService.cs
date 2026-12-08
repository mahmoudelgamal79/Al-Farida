using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlFarida.Core.Models;

namespace AlFarida.Core.Interfaces
{
    public interface ISalesService
    {
        Task<int> CreateSaleAsync(Sale sale);
        Task<Sale?> GetSaleByIdAsync(int id);
        Task<List<Sale>> GetTodaySalesAsync();
        Task<List<Sale>> GetSalesByDateRangeAsync(DateTime from, DateTime to);
    }
}
