using AlMamoun.Application.Materials;
using AlMamoun.Application.Settings;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Distribution.Visits;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>المستعمل من بطاقات كثيرة دفعة واحدة. الشروط هي شروط حذف كل بطاقة. يعمل على القاعدة التي يتصل بها نطاقه.</summary>
public sealed class CardUsage(
    IUsageChecker usage, IRepository<Account> accounts, IRepository<Customer> customers, IRepository<Material> materials, IRepository<Option> options)
{
    /// <summary>ما لا يصح حذفه من هذه البطاقات. البطاقة غير الموجودة في القاعدة ليست مستعملة.</summary>
    public async Task<HashSet<Guid>> FindUsedAsync(UnusedCardKind kind, IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        switch (kind)
        {
            case UnusedCardKind.Account:
                return await FindAccountsAsync(ids, ct, typeof(FavoriteAccount));
            case UnusedCardKind.Customer:
                // حساب الزبون يُحذف معه، فاستعماله استعمال للزبون
                var used = await usage.FindUsedAsync<Customer>(ids, ct, typeof(CustomerMaterialPrice), typeof(DistributionRoute));
                var owners = await customers.Query().AsNoTracking().Where(c => c.AccountId != Guid.Empty).Select(c => new { c.Id, c.AccountId }).ToListAsync(ct);
                var shared = owners.GroupBy(c => c.AccountId).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
                var wanted = ids.ToHashSet();
                var own = owners.FindAll(c => wanted.Contains(c.Id));
                var usedAccounts = await FindAccountsAsync(own.ConvertAll(c => c.AccountId), ct, typeof(FavoriteAccount), typeof(Customer));
                used.UnionWith(own.Where(c => shared.Contains(c.AccountId) || usedAccounts.Contains(c.AccountId)).Select(c => c.Id));
                return used;
            default:
                var found = await usage.FindUsedAsync<Material>(ids, ct, MaterialParts.OwnedTypes);
                found.UnionWith((await materials.Query().Where(m => m.Quantity != 0).Select(m => m.Id).ToListAsync(ct)).Where(ids.Contains));
                return found;
        }
    }

    private async Task<HashSet<Guid>> FindAccountsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct, params Type[] ignored)
    {
        var used = await usage.FindUsedAsync<Account>(ids, ct, ignored);
        var busy = await accounts.Query().Where(a => a.Debit != 0 || a.Credit != 0 || accounts.Query().Any(c => c.ParentId == a.Id)).Select(a => a.Id).ToListAsync(ct);
        var wanted = ids.ToHashSet();
        used.UnionWith(busy.Where(wanted.Contains));
        foreach (var value in await options.Query().Where(o => o.Name == OptionNames.PocketCustomersAccount || o.Name == OptionNames.CustomerParentAccount || o.Name == OptionNames.ProfitAccount)
            .Select(o => o.Value).ToListAsync(ct))
            used.UnionWith(wanted.Where(id => value.Contains(id.ToString(), StringComparison.OrdinalIgnoreCase)));
        return used;
    }
}
