using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>حسابات المواد والمجموعات والمستخدمين الخاصة بكل نمط فاتورة.</summary>
public sealed class MaterialAccountsEditor(
    IRepository<MaterialAccounts> rows, IRepository<BillType> billTypes, IRepository<Account> accounts)
{
    internal async Task<IReadOnlyList<BillTypeAccounts>> GetAsync(Guid ownerId, CancellationToken ct) =>
        await (
            from a in rows.Query().AsNoTracking()
            join t in billTypes.Query() on a.BillTypeId equals t.Id
            where a.ObjectId == ownerId && a.Type != MaterialAccountsOwner.Computed
            orderby t.SortNumber
            select new BillTypeAccounts
            {
                BillTypeId = a.BillTypeId, MaterialAccountId = a.MaterialAccountId, DiscountAccountId = a.DiscountAccountId,
                ExtraAccountId = a.ExtraAccountId, VatAccountId = a.VatAccountId, StoreAccountId = a.StoreAccountId,
                CostAccountId = a.CostAccountId, BonusAccountId = a.BonusAccountId, BonusContraAccountId = a.BonusContraAccountId,
                CashAccountId = a.CashAccountId
            }).ToListAsync(ct);

    /// <param name="requested">null تُبقي الحسابات الحالية.</param>
    internal async Task SetAsync(
        MaterialAccountsOwner owner, Guid ownerId, IReadOnlyList<BillTypeAccounts>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;
        if (requested.DistinctBy(r => r.BillTypeId).Count() != requested.Count)
            throw new DomainException("BillTypeAccounts", Messages.BillTypeRepeated);

        await billTypes.LoadRequiredAsync(requested.Select(r => r.BillTypeId), ct);
        await EnsureUsableAsync(requested.SelectMany(r => new[]
        {
            r.MaterialAccountId, r.DiscountAccountId, r.ExtraAccountId, r.VatAccountId, r.StoreAccountId, r.CostAccountId,
            r.BonusAccountId, r.BonusContraAccountId, r.CashAccountId
        }), ct);

        var current = await rows.Query().Where(a => a.ObjectId == ownerId && a.Type != MaterialAccountsOwner.Computed).ToListAsync(ct);
        rows.RemoveRange(current.Where(a => requested.All(r => r.BillTypeId != a.BillTypeId)));
        foreach (var r in requested)
        {
            var row = current.Find(a => a.BillTypeId == r.BillTypeId);
            if (row is null)
                await rows.AddAsync(row = new MaterialAccounts(owner, ownerId, r.BillTypeId), ct);
            row.Update(r.MaterialAccountId, r.DiscountAccountId, r.ExtraAccountId, r.VatAccountId, r.StoreAccountId, r.CostAccountId,
                r.BonusAccountId, r.BonusContraAccountId, r.CashAccountId);
        }
    }

    /// <summary>يحل محل حسابات البطاقات الهدف. المصدر: prcCopyMatAcc و prcUpdatePrGrAccounts.</summary>
    internal async Task CopyAsync(Guid sourceId, MaterialAccountsOwner owner, IReadOnlyCollection<Guid> targetIds, CancellationToken ct)
    {
        var source = await rows.Query().AsNoTracking().Where(a => a.ObjectId == sourceId).ToListAsync(ct);
        await DeleteAsync(targetIds, ct);
        await rows.AddRangeAsync(targetIds.SelectMany(id => source.Select(a => a.CopyTo(owner, id))), ct);
    }

    internal async Task DeleteAsync(IReadOnlyCollection<Guid> ownerIds, CancellationToken ct) =>
        rows.RemoveRange(await rows.Query().Where(a => ownerIds.Contains(a.ObjectId)).ToListAsync(ct));

    // المصدر: prcAccount_UpdateMatAcc
    internal async Task<int> ReplaceAccountAsync(Guid accountId, Guid newAccountId, CancellationToken ct)
    {
        await accounts.GetRequiredAsync(accountId, ct);
        await EnsureUsableAsync([newAccountId], ct);
        var found = await rows.Query().Where(a => a.MaterialAccountId == accountId || a.DiscountAccountId == accountId
            || a.ExtraAccountId == accountId || a.VatAccountId == accountId || a.StoreAccountId == accountId || a.CostAccountId == accountId
            || a.BonusAccountId == accountId || a.BonusContraAccountId == accountId || a.CashAccountId == accountId).ToListAsync(ct);
        found.ForEach(a => a.ReplaceAccount(accountId, newAccountId));
        return found.Count;
    }

    /// <summary>الحساب التوزيعي مقبول، لأن القيد يوزع مبلغه على فروعه.</summary>
    private async Task EnsureUsableAsync(IEnumerable<Guid> accountIds, CancellationToken ct)
    {
        foreach (var account in (await accounts.LoadRequiredAsync(accountIds.Where(id => id != Guid.Empty), ct)).Values)
            if (account.Type != AccountType.Distributive)
                account.EnsureAcceptsEntries();
    }
}
