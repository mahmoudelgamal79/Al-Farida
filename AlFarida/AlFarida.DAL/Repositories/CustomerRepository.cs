using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Repositories;

public class CustomerRepository : GenericRepository<Customer>
{
    public CustomerRepository(AlFaridaDbContext ctx) : base(ctx) { }

    public async Task<List<Customer>> GetWithDebtAsync() =>
        await _ctx.Customers.Where(c => c.TotalDebt > 0)
            .OrderByDescending(c => c.TotalDebt).ToListAsync();

    public async Task<Customer?> GetByPhoneAsync(string phone) =>
        await _ctx.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
}
