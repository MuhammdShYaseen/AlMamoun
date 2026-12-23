using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Stores;

/// <summary>المستودعات.</summary>
public sealed class StoreService(IRepository<Store> stores, IUsageChecker usage, IUnitOfWork unitOfWork) : IStoreService
{
    public async Task<IReadOnlyList<StoreResponse>> GetAllAsync(CancellationToken ct = default) =>
        await stores.Query().AsNoTracking().OrderBy(s => s.Code)
            .Select(s => new StoreResponse(s.Id, s.Code, s.Name, s.LatinName, s.ParentId, s.Keeper, s.Address, s.Notes))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(StoreRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await stores.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var store = new Store(request.Code ?? "", request.Name ?? "");
            store.Update(number: await stores.Query().NextNumberAsync(s => s.Number, ct), security: 1, isActive: true);
            Apply(store, request);
            if (request.ParentId is { } parentId)
                await MoveAsync(store, parentId, ct);
            await stores.AddAsync(store, ct);
            return store.Id;
        }, ct);

    public Task UpdateAsync(Guid id, StoreRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await stores.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await stores.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await MoveAsync(await stores.GetRequiredAsync(id, ct), newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var store = await stores.GetRequiredAsync(id, ct);
            store.EnsureCanDelete(await stores.Query().AnyAsync(s => s.ParentId == id, ct), await usage.IsUsedAsync<Store>(id, ct));
            stores.Remove(store);
            return true;
        }, ct);

    private async Task MoveAsync(Store store, Guid newParentId, CancellationToken ct) =>
        store.MoveTo(newParentId, await stores.LoadParentsAsync(s => new CardParent(s.Id, s.ParentId), ct));

    private static void Apply(Store store, StoreRequest request) =>
        store.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes,
            address: request.Address, keeper: request.Keeper);
}
