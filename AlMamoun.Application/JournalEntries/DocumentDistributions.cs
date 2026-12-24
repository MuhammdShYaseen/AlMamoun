using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Application.JournalEntries;

/// <summary>
/// نسب التوزيع التي يحددها المستند نفسه بدل نسب البطاقة.
/// لا يحفظ بنفسه: الحفظ يتم في نهاية IUnitOfWork.ExecuteAsync.
/// </summary>
public sealed class DocumentDistributions(
    IRepository<DistributionRatioOverride> ratios,
    IRepository<Account> accounts,
    IRepository<CompositeAccountItem> accountItems,
    IRepository<CostCenter> costCenters,
    IRepository<CostCenterItem> costCenterItems)
{
    internal async Task<IReadOnlyList<DocumentDistribution>> GetAsync(Guid documentId, DistributionField[] fields, CancellationToken ct)
    {
        var rows = await ratios.Query().AsNoTracking().Where(r => r.ParentId == documentId).OrderBy(r => r.Number).ToListAsync(ct);
        var columns = fields.Where(f => f != DistributionField.BillAdjustmentAccount).ToDictionary(f => DistributionRatioOverride.ColumnOf(f));
        return [.. rows.Where(r => columns.ContainsKey(r.ControlDbColumn) || int.TryParse(r.ControlDbColumn, out _)).GroupBy(r => (r.ControlDbColumn, r.DistributiveId)).Select(g =>
        {
            var isAdjustment = int.TryParse(g.Key.ControlDbColumn, out var number);
            return new DocumentDistribution
            {
                Field = isAdjustment ? DistributionField.BillAdjustmentAccount : columns[g.Key.ControlDbColumn],
                AdjustmentNumber = number,
                DistributiveId = g.Key.DistributiveId,
                Items = [.. g.Select(r => new CompositeItemRequest { Id = r.ItemId, Ratio = r.Ratio })]
            };
        })];
    }

    /// <param name="distributions">null تُبقي النسب الحالية، والقائمة تحل محلها كلها.</param>
    /// <param name="fields">الحقول المتاحة في هذا النوع من المستندات.</param>
    internal async Task SetAsync(
        Guid documentId, IReadOnlyList<DocumentDistribution>? distributions, DistributionField[] fields, CancellationToken ct)
    {
        if (distributions is null)
            return;

        await DeleteAsync(documentId, ct);
        foreach (var d in distributions)
        {
            if (!fields.Contains(d.Field))
                throw new DomainException("DistributionField", Messages.DistributionFieldNotAllowed, d.Field);

            var (card, allowed) = await LoadAsync(d, ct);
            if (d.Items.FirstOrDefault(i => !allowed.Contains(i.Id)) is not null)
                throw new DomainException("CompositeItems", Messages.DistributionItemUnknown, card);
            CompositeItems.EnsureValid(card, [.. d.Items.Select(i => (i.Id, i.Ratio))], isDistributive: true, _ => []);

            foreach (var (item, index) in d.Items.Select((i, n) => (i, n)))
            {
                var row = new DistributionRatioOverride(documentId);
                row.Update(distributiveId: d.DistributiveId, itemId: item.Id, ratio: item.Ratio, number: index,
                    controlDbColumn: DistributionRatioOverride.ColumnOf(d.Field, d.AdjustmentNumber));
                await ratios.AddAsync(row, ct);
            }
        }
    }

    /// <summary>تُحذف النسب مع مستندها. المصدر: trg_bu000_delete و trg_ch000_delete و trg_bt000_delete.</summary>
    internal async Task DeleteAsync(Guid documentId, CancellationToken ct) =>
        ratios.RemoveRange(await ratios.Query().Where(r => r.ParentId == documentId).ToListAsync(ct));

    /// <summary>البطاقة التوزيعية وفروعها. النسب لا تتغير في المستند إلا إذا سمحت البطاقة بذلك.</summary>
    private async Task<(CardEntity Card, List<Guid> Items)> LoadAsync(DocumentDistribution d, CancellationToken ct)
    {
        if (d.Field is DistributionField.BillCostCenter or DistributionField.ChequeCostCenter or DistributionField.ChequePortfolioCostCenter)
        {
            var center = await costCenters.GetRequiredAsync(d.DistributiveId, ct);
            EnsureChangeable(center, center.Type == CostCenterType.Distributive && center.IsChangeableRatio);
            return (center, await costCenterItems.Query().Where(i => i.ParentId == center.Id).Select(i => i.ItemCostCenterId).ToListAsync(ct));
        }

        var account = await accounts.GetRequiredAsync(d.DistributiveId, ct);
        EnsureChangeable(account, account.Type == AccountType.Distributive && account.IsChangeableRatio);
        return (account, await accountItems.Query().Where(i => i.ParentId == account.Id).Select(i => i.ItemAccountId).ToListAsync(ct));

        static void EnsureChangeable(CardEntity card, bool changeable)
        {
            if (!changeable)
                throw new DomainException("DistributionRatio", Messages.RatiosNotChangeable, card);
        }
    }
}
