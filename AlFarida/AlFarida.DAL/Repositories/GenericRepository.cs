using AlFarida.Core.Interfaces;
using AlFarida.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace AlFarida.DAL.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly AlFaridaDbContext _ctx;
    protected readonly DbSet<T> _set;

    public GenericRepository(AlFaridaDbContext ctx) { _ctx = ctx; _set = ctx.Set<T>(); }

    public async Task<List<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    public async Task AddAsync(T entity) { await _set.AddAsync(entity); await _ctx.SaveChangesAsync(); }
    public async Task UpdateAsync(T entity) { _set.Update(entity); await _ctx.SaveChangesAsync(); }
    public async Task DeleteAsync(T entity) { _set.Remove(entity); await _ctx.SaveChangesAsync(); }
}