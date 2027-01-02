using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Common;

/// <summary>خيارات منع استعمال البطاقة الرئيسية، أي التي تحتها بطاقات: المستودع ومركز الكلفة والمجموعة.</summary>
public sealed class MainCards(
    IRepository<Option> options,
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    IRepository<MaterialGroup> groups)
{
    internal Task EnsureStoresAllowedAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
        EnsureAllowedAsync(stores, OptionNames.MainStoreIsPrevented, ids, stores.Query().Select(s => s.ParentId), ct);

    /// <summary>المراكز موجودة، وليست رئيسية إذا كان الخيار مفعّلاً.</summary>
    internal async Task EnsureCostCentersAllowedAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var used = ids.ToList();
        await costCenters.EnsureExistAsync(ct, used.Select(id => (Guid?)id));
        await EnsureAllowedAsync(costCenters, OptionNames.MainCostCenterIsPrevented, used, costCenters.Query().Select(c => c.ParentId), ct);
    }

    internal Task EnsureGroupAllowedAsync(Guid id, CancellationToken ct) =>
        EnsureAllowedAsync(groups, OptionNames.MainGroupIsPrevented, [id], groups.Query().Select(g => g.ParentId), ct);

    private async Task EnsureAllowedAsync<TCard>(
        IRepository<TCard> cards, string option, IEnumerable<Guid> ids, IQueryable<Guid> parents, CancellationToken ct) where TCard : CardEntity
    {
        var used = ids.Where(id => id != Guid.Empty).Distinct().ToList();
        if (used.Count == 0 || !await options.IsOnAsync(option, ct))
            return;
        if (await cards.Query().FirstOrDefaultAsync(c => used.Contains(c.Id) && parents.Contains(c.Id), ct) is { } main)
            throw new DomainException("MainCard", Messages.MainCardNotAllowed, main);
    }
}
