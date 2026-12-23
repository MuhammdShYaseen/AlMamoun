namespace AlMamoun.Domain.Interfaces.Repositories;

/// <summary>
/// Generic repository contract for all Aggregate Roots.
/// Complex queries are built via Query() using LINQ directly in the service layer.
/// </summary>
public interface IRepository<TEntity> where TEntity : AggregateRoot
{
    // ── Queries ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns the tracked aggregate with its child collections loaded.
    /// Changes made through its methods are saved by IUnitOfWork, so no Update() is needed.
    /// </summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Entry point for all custom queries.
    /// Use with .Where() .Select() etc. in the service layer.
    /// </summary>
    IQueryable<TEntity> Query();

    // ── Commands ──────────────────────────────────────────────────────────────
    Task AddAsync(TEntity entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
}
