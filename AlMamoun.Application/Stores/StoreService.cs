using AlMamoun.Application.Settings;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Stores;

/// <summary>المستودعات.</summary>
public sealed class StoreService(
    IRepository<Store> stores,
    IRepository<StoreItem> storeItems,
    IRepository<Account> accounts,
    CardScope scope,
    CardAccess access,
    CustomFieldEditor customFields,
    IUsageChecker usage,
    OperationLog log,
    IUnitOfWork unitOfWork) : IStoreService
{
    public async Task<IReadOnlyList<StoreResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var canSee = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        return (await stores.Query().AsNoTracking().OrderBy(s => s.Code)
            .Select(s => new StoreResponse(s.Id, s.Code, s.Name, s.LatinName, s.ParentId, s.Kind, s.IsActive, s.Keeper, s.Address, s.Notes))
            .ToListAsync(ct)).FindAll(s => canSee(s.Id));
    }

    public async Task<StoreDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var s = await stores.GetRequiredAsync(id, ct);
        await EnsureAsync(PermissionOperation.Browse, s, ct);
        var items = await (
            from i in storeItems.Query().AsNoTracking()
            join x in stores.Query() on i.StoreId equals x.Id
            where i.ParentId == id
            orderby x.Code
            select new { x.Id, x.Code, x.Name, x.LatinName }).ToListAsync(ct);
        return new StoreDetails(s.Id, s.Number, s.Code, s.Name, s.LatinName, s.ParentId, s.Kind,
            [.. items.Select(i => new CompositeItemResponse(i.Id, i.Code, LocalName.Of(i.Name, i.LatinName), 0))],
            s.AccountId, s.Keeper, s.Address, s.Notes, s.StorageCapacity, s.IsActive, s.Security,
            await customFields.GetAsync(CustomFieldTarget.Store, id, ct));
    }

    public Task<Guid> CreateAsync(StoreRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    /// <param name="id">معرّف السجل المستورد.</param>
    internal async Task<Guid> AddAsync(StoreRequest request, CancellationToken ct, Guid? id = null)
    {
        await EnsureAsync(PermissionOperation.Enter, request.Security ?? 1, request.ParentId ?? Guid.Empty, ct);
        await stores.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var store = new Store(request.Code ?? "", request.Name ?? "");
        store.KeepImportedId(id);
        store.Update(number: await stores.Query().NextNumberAsync(s => s.Number, ct), security: 1, isActive: true);
        await ApplyAsync(store, request, ct);
        if (request.ParentId is { } parentId)
            await MoveAsync(store, parentId, ct);
        await access.PlaceAsync(store, ct);
        await stores.AddAsync(store, ct);
        await log.RecordAsync(UserLogOperation.Store, store, UserLogEvent.Add, ct);
        await SetItemsAsync(store, request.ItemIds, ct);
        await customFields.SaveAsync(CustomFieldTarget.Store, store.Id, request.CustomFields, isNew: true, ct);
        return store.Id;
    }

    public Task UpdateAsync(Guid id, StoreRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await stores.EnsureCodeIsFreeAsync(request.Code, id, ct);
            var store = await stores.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Modify, store, ct, request.Security ?? 0);
            await log.RecordAsync(UserLogOperation.Store, store, UserLogEvent.Modify, ct);
            if (request.Kind is { } kind && kind != store.Kind)
                store.EnsureCanChangeKind(kind, await stores.Query().AnyAsync(s => s.ParentId == id, ct) || await IsUsedAsync(id, ct));
            await ApplyAsync(store, request, ct);
            await SetItemsAsync(store, request.ItemIds, ct);
            await customFields.SaveAsync(CustomFieldTarget.Store, id, request.CustomFields, isNew: false, ct);
            return true;
        }, ct);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var store = await stores.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Modify, store, ct);
            await log.RecordAsync(UserLogOperation.Store, store, UserLogEvent.Modify, ct);
            await MoveAsync(store, newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var store = await stores.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Delete, store, ct);
            store.EnsureCanDelete(await stores.Query().AnyAsync(s => s.ParentId == id, ct), await IsUsedAsync(id, ct));
            storeItems.RemoveRange(await storeItems.Query().Where(i => i.ParentId == id).ToListAsync(ct));
            await customFields.DeleteAsync(CustomFieldTarget.Store, id, ct);
            await log.RecordAsync(UserLogOperation.Store, store, UserLogEvent.Delete, ct);
            stores.Remove(store);
            return true;
        }, ct);

    private Task EnsureAsync(PermissionOperation operation, Store card, CancellationToken ct, int newSecurity = 0) =>
        access.EnsureAsync(PermissionSubject.Store, operation, card, ct, newSecurity, card.ParentId);

    private Task EnsureAsync(PermissionOperation operation, int security, Guid parentId, CancellationToken ct) =>
        access.EnsureAsync(PermissionSubject.Store, operation, security, ct, parentId);

    private Task<bool> IsUsedAsync(Guid id, CancellationToken ct) => usage.IsUsedAsync<Store>(id, ct);

    private async Task MoveAsync(Store store, Guid newParentId, CancellationToken ct) =>
        store.MoveTo(newParentId, await stores.LoadParentsAsync(s => new CardParent(s.Id, s.ParentId), ct));

    /// <param name="requested">null تُبقي المستودعات الحالية.</param>
    private async Task SetItemsAsync(Store store, IReadOnlyList<Guid>? requested, CancellationToken ct)
    {
        var current = await storeItems.Query().Where(i => i.ParentId == store.Id).ToListAsync(ct);
        if (store.Kind == StoreKind.Normal)
        {
            if (requested is { Count: > 0 })
                throw new DomainException("CompositeItems", Messages.CompositeItemsNotAllowed, store);
            storeItems.RemoveRange(current);
            return;
        }
        if (requested is null)
            return;

        var cards = await stores.LoadRequiredAsync(requested, ct);
        var below = await scope.LoadStoreChildrenAsync(ct);
        CompositeItems.EnsureValid(store, [.. requested.Select(i => (i, 0m))], isDistributive: false, below);
        // المصدر: prcCheckCollectiveStoreItems. مستودع مشمول مرتين تُحسب كميته مرتين
        foreach (var id in requested)
            if (Hierarchy.Expand([id], below).Skip(1).FirstOrDefault(s => cards.ContainsKey(s.Id)) is { Level: > 0 } inner)
                throw new DomainException("CompositeItems", Messages.StoreItemsOverlap, cards[inner.Id]);

        storeItems.RemoveRange(current.Where(i => !requested.Contains(i.StoreId)));
        await storeItems.AddRangeAsync(requested.Where(id => current.All(i => i.StoreId != id)).Select(id => new StoreItem(id, store.Id)), ct);
    }

    private async Task ApplyAsync(Store store, StoreRequest request, CancellationToken ct)
    {
        if (request.AccountId is { } accountId && accountId != Guid.Empty)
            (await accounts.GetRequiredAsync(accountId, ct)).EnsureAcceptsEntries();
        store.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes,
            address: request.Address, keeper: request.Keeper, accountId: request.AccountId, kind: request.Kind,
            storageCapacity: request.StorageCapacity, isActive: request.IsActive, security: request.Security);
    }
}
