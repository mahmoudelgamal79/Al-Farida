using AlFarida.Core.Models;
using AlFarida.DAL.Context;
using AlFarida.DAL.Repositories;

namespace AlFarida.BLL.Services;

public class CustomerService
{
    private readonly AlFaridaDbContext _ctx = new();
    private readonly CustomerRepository _repo;

    public CustomerService() => _repo = new CustomerRepository(_ctx);

    public Task<List<Customer>> GetAllAsync() => _repo.GetAllAsync();
    public Task<List<Customer>> GetWithDebtAsync() => _repo.GetWithDebtAsync();
    public Task<Customer?> GetByPhoneAsync(string ph) => _repo.GetByPhoneAsync(ph);
    public Task<Customer?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public async Task AddAsync(Customer c) => await _repo.AddAsync(c);
    public async Task UpdateAsync(Customer c) => await _repo.UpdateAsync(c);

    public async Task DeleteAsync(int customerId)
    {
        // Safety: refuse to delete a customer with outstanding debt; require zeroing
        // the debt first via payments or admin adjustment.
        var c = await _repo.GetByIdAsync(customerId);
        if (c == null) return;
        if (c.TotalDebt > 0)
            throw new InvalidOperationException(
                "لا يمكن حذف عميل لديه دين متبقٍ. سجّل الدفعة أو اضبط الدين أولًا.");
        await _repo.DeleteAsync(c);
    }

    public async Task RecordPaymentAsync(int customerId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("المبلغ المدفوع يجب أن يكون موجبًا.", nameof(amount));
        var c = await _repo.GetByIdAsync(customerId);
        if (c == null) return;
        c.TotalDebt = Math.Max(0, c.TotalDebt - amount);
        await _repo.UpdateAsync(c);
    }
}
