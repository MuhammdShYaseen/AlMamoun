using AlMamoun.Application.Settings;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.CostCenters;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.CostCenters;

/// <summary>شجرة مراكز الكلفة.</summary>
public sealed class CostCenterService(
    IRepository<CostCenter> costCenters,
    IRepository<CostCenterItem> costCenterItems,
    IRepository<JournalEntry> entries,
    IRepository<CostCenterBudgetOrder> budgetOrder,
    CustomFieldEditor customFields,
    CardAccess access,
    IUsageChecker usage,
    OperationLog log,
    IUnitOfWork unitOfWork) : ICostCenterService
{
    public async Task<IReadOnlyList<CostCenterResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var canSee = await access.TreeAsync(PermissionSubject.CostCenter, PermissionOperation.Browse, ct);
        return (await costCenters.Query().AsNoTracking().OrderBy(c => c.Code)
            .Select(c => new CostCenterResponse(c.Id, c.Code, c.Name, c.LatinName, c.ParentId, c.Type, c.Debit, c.Credit))
            .ToListAsync(ct)).FindAll(c => canSee(c.Id));
    }

    public async Task<CostCenterDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var c = await costCenters.GetRequiredAsync(id, ct);
        await EnsureAsync(PermissionOperation.Browse, c, ct);
        var items = await (
            from i in costCenterItems.Query().AsNoTracking()
            join x in costCenters.Query() on i.ItemCostCenterId equals x.Id
            where i.ParentId == id
            orderby i.Number
            select new { x.Id, x.Code, x.Name, x.LatinName, i.Rate }).ToListAsync(ct);
        return new CostCenterDetails(c.Id, c.Number, c.Code, c.Name, c.LatinName, c.Notes, c.Security, c.ParentId, c.Type,
            [.. items.Select(i => new CompositeItemResponse(i.Id, i.Code, LocalName.Of(i.Name, i.LatinName), i.Rate))],
            c.IsChangeableRatio, c.Debit, c.Credit, await customFields.GetAsync(CustomFieldTarget.CostCenter, id, ct));
    }

    public Task<Guid> CreateAsync(CostCenterRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    /// <param name="id">معرّف السجل المستورد.</param>
    internal async Task<Guid> AddAsync(CostCenterRequest request, CancellationToken ct, Guid? id = null)
    {
        await EnsureAsync(PermissionOperation.Enter, request.Security ?? 1, request.ParentId ?? Guid.Empty, ct);
        await costCenters.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var center = new CostCenter(request.Code ?? "", request.Name ?? "");
        center.KeepImportedId(id);
        center.Update(number: await costCenters.Query().NextNumberAsync(c => c.Number, ct), security: 1);
        Apply(center, request);
        if (request.ParentId is { } parentId)
            await MoveAsync(center, parentId, ct);
        await access.PlaceAsync(center, ct);
        await costCenters.AddAsync(center, ct);
        await log.RecordAsync(UserLogOperation.CostCenter, center, UserLogEvent.Add, ct);
        await SetItemsAsync(center, request.Items, ct);
        await customFields.SaveAsync(CustomFieldTarget.CostCenter, center.Id, request.CustomFields, isNew: true, ct);
        return center.Id;
    }

    public Task UpdateAsync(Guid id, CostCenterRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ModifyAsync(id, request, ct);
            return true;
        }, ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task ModifyAsync(Guid id, CostCenterRequest request, CancellationToken ct)
    {
        await costCenters.EnsureCodeIsFreeAsync(request.Code, id, ct);
        var center = await costCenters.GetRequiredAsync(id, ct);
        await EnsureAsync(PermissionOperation.Modify, center, ct, request.Security ?? 0);
        await log.RecordAsync(UserLogOperation.CostCenter, center, UserLogEvent.Modify, ct);
        if (request.Type is { } type && type != center.Type)
            center.EnsureCanChangeType(type, await costCenters.Query().AnyAsync(c => c.ParentId == id, ct)
                || await entries.Query().AnyAsync(e => e.Lines.Any(l => l.CostCenterId == id), ct));
        Apply(center, request);
        await SetItemsAsync(center, request.Items, ct);
        await customFields.SaveAsync(CustomFieldTarget.CostCenter, id, request.CustomFields, isNew: false, ct);
    }

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var center = await costCenters.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Modify, center, ct);
            await log.RecordAsync(UserLogOperation.CostCenter, center, UserLogEvent.Modify, ct);
            await MoveAsync(center, newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var center = await costCenters.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Delete, center, ct);
            center.EnsureCanDelete(await costCenters.Query().AnyAsync(c => c.ParentId == id, ct),
                await usage.IsUsedAsync<CostCenter>(id, ct, typeof(CostCenterBudgetOrder)));
            costCenterItems.RemoveRange(await costCenterItems.Query().Where(i => i.ParentId == id).ToListAsync(ct));
            budgetOrder.RemoveRange(await budgetOrder.Query().Where(o => o.CostCenterId == id).ToListAsync(ct));
            await customFields.DeleteAsync(CustomFieldTarget.CostCenter, id, ct);
            await log.RecordAsync(UserLogOperation.CostCenter, center, UserLogEvent.Delete, ct);
            costCenters.Remove(center);
            return true;
        }, ct);

    private Task EnsureAsync(PermissionOperation operation, CostCenter card, CancellationToken ct, int newSecurity = 0) =>
        access.EnsureAsync(PermissionSubject.CostCenter, operation, card, ct, newSecurity, card.ParentId);

    private Task EnsureAsync(PermissionOperation operation, int security, Guid parentId, CancellationToken ct) =>
        access.EnsureAsync(PermissionSubject.CostCenter, operation, security, ct, parentId);

    private async Task MoveAsync(CostCenter center, Guid newParentId, CancellationToken ct)
    {
        var all = await costCenters.Query().ToDictionaryAsync(c => c.Id, ct);
        new CostCenterTree(all.GetValueOrDefault).Move(center, newParentId);
    }

    /// <param name="requested">null تُبقي الفروع الحالية.</param>
    private async Task SetItemsAsync(CostCenter center, IReadOnlyList<CompositeItemRequest>? requested, CancellationToken ct)
    {
        var current = await costCenterItems.Query().Where(i => i.ParentId == center.Id).ToListAsync(ct);
        if (!center.HasItems)
        {
            if (requested is { Count: > 0 })
                throw new DomainException("CompositeItems", Messages.CompositeItemsNotAllowed, center);
            costCenterItems.RemoveRange(current);
            return;
        }
        if (requested is null && current.Count > 0)
            return;

        requested ??= [];
        foreach (var item in (await costCenters.LoadRequiredAsync(requested.Select(i => i.Id), ct)).Values)
            center.EnsureCanContain(item);
        CompositeItems.EnsureValid(center, [.. requested.Select(i => (i.Id, i.Ratio))], center.Type == CostCenterType.Distributive, _ => []);

        costCenterItems.RemoveRange(current);
        foreach (var (item, index) in requested.Select((i, n) => (i, n)))
        {
            var row = new CostCenterItem(center.Id);
            row.Update(number: index, itemCostCenterId: item.Id, rate: item.Ratio);
            await costCenterItems.AddAsync(row, ct);
        }
    }

    private static void Apply(CostCenter center, CostCenterRequest request) =>
        center.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes,
            security: request.Security, type: request.Type, isChangeableRatio: request.IsChangeableRatio);
}
