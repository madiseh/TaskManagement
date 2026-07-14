using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Persistence.Context;

namespace TaskManagement.Persistence.Repositories;

public sealed class GenericRepository<T>(TaskManagementDbContext context) : IGenericRepository<T> where T: class {
    private readonly DbSet<T> _set = context.Set<T>();
    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) => await _set.FindAsync([id], ct);
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) => await _set.AsNoTracking().ToListAsync(ct);
    public async Task<T> AddAsync(T entity, CancellationToken ct = default) {
        await _set.AddAsync(entity, ct);
        return entity;
    }
    public void Update(T entity) => _set.Update(entity);
    public void Delete(T entity) => _set.Remove(entity);
    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) => await _set.FindAsync([id], ct) is not null;
    public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> s, CancellationToken ct = default) {
        IQueryable<T> q = _set.AsNoTracking();
        if (s.Criteria is not null)q = q.Where(s.Criteria);
        if (s.OrderBy is not null)q = s.OrderBy(q);
        return await q.ToListAsync(ct);
    }
    public Task<int> CountAsync(CancellationToken ct = default) => _set.CountAsync(ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
