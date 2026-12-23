using AlMamoun.Domain.Common;
using AlMamoun.Domain.Interfaces.Repositories;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.Repositories;

public class Repository<TEntity>(AlMamounContext context) : IRepository<TEntity> where TEntity : AggregateRoot
{
    private readonly DbSet<TEntity> _set = context.Set<TEntity>();

    // ── Queries ───────────────────────────────────────────────────────────────

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _set.FirstOrDefaultAsync(e => e.Id == id, ct);

    /// <summary>
    /// Child collections are loaded automatically.
    /// For lists that do not need them, use .Select() or chain .IgnoreAutoIncludes().
    /// </summary>
    public IQueryable<TEntity> Query()
        => _set.AsQueryable();

    // ── Commands ──────────────────────────────────────────────────────────────

    public async Task AddAsync(TEntity entity, CancellationToken ct = default)
        => await _set.AddAsync(entity, ct);

    public Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default)
        => _set.AddRangeAsync(entities, ct);

    public void Remove(TEntity entity)
        => _set.Remove(entity);

    public void RemoveRange(IEnumerable<TEntity> entities)
        => _set.RemoveRange(entities);
}
