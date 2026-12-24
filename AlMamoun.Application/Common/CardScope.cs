using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Common;

/// <summary>
/// ما تشمله البطاقة في التقارير: أبناؤها بكل مستوياتهم، وفروعها إذا كانت تجميعية.
/// المصدر: fnGetAccountsList و fnGetCostsList و fnGetStoresList.
/// </summary>
public sealed class CardScope(
    IRepository<Account> accounts,
    IRepository<CompositeAccountItem> accountItems,
    IRepository<CostCenter> costCenters,
    IRepository<CostCenterItem> costCenterItems,
    IRepository<Store> stores,
    IRepository<StoreItem> storeItems)
{
    internal async Task<List<(Guid Id, int Level)>> OfAccountAsync(Guid id, CancellationToken ct)
    {
        var type = (await accounts.GetRequiredAsync(id, ct)).Type;
        var children = (await accounts.Query().AsNoTracking().OrderBy(a => a.Code)
            .Select(a => new CardParent(a.Id, a.ParentId)).ToListAsync(ct)).ToLookup(a => a.ParentId, a => a.Id);
        // الحساب التجميعي تحت حساب عادي لا يدخل في رصيده، حتى لا يُحسب المبلغ مرتين
        if (type is AccountType.Normal)
            return Hierarchy.Expand([id], i => children[i]);

        var items = (await (
            from i in accountItems.Query().AsNoTracking()
            join a in accounts.Query() on i.ParentId equals a.Id
            where a.Type == AccountType.Composite
            orderby i.Item
            select new CardParent(i.ItemAccountId, i.ParentId)).ToListAsync(ct)).ToLookup(i => i.ParentId, i => i.Id);
        return Hierarchy.Expand([id], i => children[i].Concat(items[i]));
    }

    internal async Task<List<Guid>> OfCostCenterAsync(Guid id, CancellationToken ct)
    {
        var type = (await costCenters.GetRequiredAsync(id, ct)).Type;
        var children = (await costCenters.Query().AsNoTracking()
            .Select(c => new CardParent(c.Id, c.ParentId)).ToListAsync(ct)).ToLookup(c => c.ParentId, c => c.Id);
        List<Guid> roots = type == CostCenterType.Composite
            ? await costCenterItems.Query().Where(i => i.ParentId == id).Select(i => i.ItemCostCenterId).ToListAsync(ct)
            : [id];
        return [.. Hierarchy.Expand(roots, i => children[i]).Select(c => c.Id)];
    }

    internal async Task<List<Guid>> OfStoreAsync(Guid id, CancellationToken ct)
    {
        await stores.GetRequiredAsync(id, ct);
        var below = await LoadStoreChildrenAsync(ct);
        return [.. Hierarchy.Expand([id], below).Select(s => s.Id)];
    }

    /// <summary>ما تحت كل مستودع مباشرة: أبناؤه، ومستودعات التجميعي.</summary>
    internal async Task<Func<Guid, IEnumerable<Guid>>> LoadStoreChildrenAsync(CancellationToken ct)
    {
        var children = (await stores.Query().AsNoTracking()
            .Select(s => new CardParent(s.Id, s.ParentId)).ToListAsync(ct)).ToLookup(s => s.ParentId, s => s.Id);
        var items = (await storeItems.Query().AsNoTracking()
            .Select(i => new CardParent(i.StoreId, i.ParentId)).ToListAsync(ct)).ToLookup(i => i.ParentId, i => i.Id);
        return id => children[id].Concat(items[id]);
    }
}
