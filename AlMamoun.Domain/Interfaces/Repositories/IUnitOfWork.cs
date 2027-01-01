namespace AlMamoun.Domain.Interfaces.Repositories;

/// <summary>
/// Saves the changes of all repositories together in one transaction.
/// Posting an entry changes the entry, its accounts and its cost centers: all are saved, or none.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves inside a running operation, then forgets every loaded entity, so a long import does not slow down with each row.
    /// Entities loaded before it must not be used after it.
    /// </summary>
    Task SaveAndForgetAsync(CancellationToken ct = default);

    /// <summary>
    /// Runs a whole operation in one transaction and saves its changes at the end; on failure nothing is saved.
    /// Operations run one at a time: account balances, stock quantities and numbers are read, changed, then written,
    /// so two users posting together would otherwise overwrite each other's result.
    /// Load everything inside the operation: entities loaded before it are detached.
    /// </summary>
    Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> operation, CancellationToken ct = default);
}
