using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Reports;

/// <summary>يكمل أسطر القيود للعرض: الأسماء، والمستند الذي ولّد القيد، ومادة القلم. المصدر: prcGeneralLedger و repJournal و fnGetMatDataByRelatedEntry.</summary>
public sealed class ReportLines(
    IRepository<JournalEntrySource> sources,
    IRepository<Currency> currencies,
    IRepository<CostCenter> costCenters,
    IRepository<Branch> branches,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IRepository<Cheque> cheques,
    IRepository<Bill> bills,
    IRepository<Material> materials)
{
    /// <summary>قائمة طويلة من المعرّفات في استعلام واحد أبطأ من عدة استعلامات.</summary>
    private const int Chunk = 1000;

    internal async Task<List<ReportLine>> BuildAsync(
        IReadOnlyList<EntryRow> rows, AccountTree tree, Func<decimal, Guid, decimal, DateTime, decimal> convert, CancellationToken ct)
    {
        if (rows.Count == 0)
            return [];
        var currencyCodes = await currencies.Query().ToDictionaryAsync(c => c.Id, c => c.Code, ct);
        var centers = await costCenters.Query().Select(c => new { c.Id, c.Name, c.LatinName }).ToDictionaryAsync(c => c.Id, c => LocalName.Of(c.Name, c.LatinName), ct);
        var branchNames = await branches.Query().Select(b => new { b.Id, b.Name, b.LatinName }).ToDictionaryAsync(b => b.Id, b => LocalName.Of(b.Name, b.LatinName), ct);
        var origins = await OriginsAsync(rows, ct);
        var goods = await MaterialsAsync(rows, ct);

        return [.. rows.Select(r =>
        {
            var (l, rate) = (r.Line, r.Line.CurrencyRate == 0 ? 1 : r.Line.CurrencyRate);
            var account = tree.Cards.GetValueOrDefault(l.AccountId);
            var contra = tree.Cards.GetValueOrDefault(l.ContraAccountId);
            return new ReportLine
            {
                EntryId = r.EntryId, LineId = l.Id, EntryNumber = r.EntryNumber, Date = l.Date, IsPosted = r.IsPosted,
                PostedDate = r.IsPosted && r.PostedDate != Entity.NoDate ? r.PostedDate : null,
                AccountId = l.AccountId, AccountCode = account?.Code ?? "", AccountName = account?.Name ?? "",
                Debit = convert(l.Debit, l.CurrencyId, rate, l.Date), Credit = convert(l.Credit, l.CurrencyId, rate, l.Date),
                OwnDebit = l.Debit / rate, OwnCredit = l.Credit / rate, CurrencyId = l.CurrencyId, CurrencyCode = currencyCodes.GetValueOrDefault(l.CurrencyId, ""),
                CurrencyRate = rate, Notes = l.Notes, EntryNotes = r.EntryNotes,
                ContraAccountId = l.ContraAccountId, ContraAccountCode = contra?.Code ?? "", ContraAccountName = contra?.Name ?? "",
                CostCenterId = l.CostCenterId, CostCenterName = centers.GetValueOrDefault(l.CostCenterId, ""), Class = l.Class,
                BranchId = r.BranchId, BranchName = branchNames.GetValueOrDefault(r.BranchId, ""), Origin = origins[r.EntryId],
                Material = l.BillItemId != Guid.Empty && goods.TryGetValue(l.BillItemId, out var item) ? item(l.AccountId) : null
            };
        })];
    }

    private async Task<Dictionary<Guid, EntryOrigin>> OriginsAsync(IReadOnlyList<EntryRow> rows, CancellationToken ct)
    {
        var links = new Dictionary<Guid, JournalEntrySource>();
        foreach (var ids in rows.Select(r => r.EntryId).Distinct().Chunk(Chunk))
            foreach (var link in await sources.Query().AsNoTracking().Where(s => ids.Contains(s.JournalEntryId)).ToListAsync(ct))
                links.TryAdd(link.JournalEntryId, link);

        var (names, chequeNames) = await TypeNamesAsync(ct);
        var chequeNumbers = new Dictionary<Guid, string>();
        var chequeTypeIds = chequeNames.Keys.ToHashSet();
        foreach (var ids in rows.Where(r => chequeTypeIds.Contains(r.TypeId) && links.ContainsKey(r.EntryId)).Select(r => links[r.EntryId].SourceId).Distinct().Chunk(Chunk))
            foreach (var c in await cheques.Query().Where(c => ids.Contains(c.Id)).Select(c => new { c.Id, c.ChequeNumber }).ToListAsync(ct))
                chequeNumbers[c.Id] = c.ChequeNumber;

        var result = new Dictionary<Guid, EntryOrigin>();
        foreach (var r in rows)
        {
            if (result.ContainsKey(r.EntryId))
                continue;
            var link = links.GetValueOrDefault(r.EntryId);
            var name = !chequeNames.TryGetValue(r.TypeId, out var cheque) ? names.GetValueOrDefault(r.TypeId, "")
                : link is not null && chequeNumbers.TryGetValue(link.SourceId, out var number) ? $"{cheque}: {number}" : cheque;
            result[r.EntryId] = new EntryOrigin(link?.SourceType ?? JournalEntrySourceType.None, link?.SourceId ?? Guid.Empty, link?.SourceNumber ?? 0, name);
        }
        return result;
    }

    /// <summary>أسماء الأنماط المختصرة: الفواتير والسندات، ثم الأوراق المالية.</summary>
    internal async Task<(Dictionary<Guid, string> Documents, Dictionary<Guid, string> Cheques)> TypeNamesAsync(CancellationToken ct)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var t in await billTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName, t.Abbreviation, t.LatinAbbreviation }).ToListAsync(ct))
            names[t.Id] = Short(t.Name, t.LatinName, t.Abbreviation, t.LatinAbbreviation);
        foreach (var t in await voucherTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName, t.Abbreviation, t.LatinAbbreviation }).ToListAsync(ct))
            names[t.Id] = Short(t.Name, t.LatinName, t.Abbreviation, t.LatinAbbreviation);
        return (names, (await chequeTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName, t.Abbreviation, t.LatinAbbreviation }).ToListAsync(ct))
            .ToDictionary(t => t.Id, t => Short(t.Name, t.LatinName, t.Abbreviation, t.LatinAbbreviation)));
    }

    private static string Short(string name, string latinName, string abbreviation, string latinAbbreviation) =>
        LocalName.Of(abbreviation, latinAbbreviation) is { Length: > 0 } text ? text : LocalName.Of(name, latinName);

    /// <summary>لكل قلم دالة تعطي مادته، لأن كمية حساب الهدايا هي كمية الهدية.</summary>
    private async Task<Dictionary<Guid, Func<Guid, LineMaterial>>> MaterialsAsync(IReadOnlyList<EntryRow> rows, CancellationToken ct)
    {
        var result = new Dictionary<Guid, Func<Guid, LineMaterial>>();
        foreach (var ids in rows.Select(r => r.Line.BillItemId).Where(id => id != Guid.Empty).Distinct().Chunk(Chunk))
        {
            var items = await (
                from b in bills.Query().IgnoreAutoIncludes()
                from i in b.Items
                join t in billTypes.Query() on b.BillTypeId equals t.Id
                where ids.Contains(i.Id)
                select new
                {
                    i.Id, i.MaterialId, i.Quantity, i.BonusQuantity, i.Unit, Bonus = b.BonusAccountId, BonusContra = b.BonusContraAccountId,
                    t.DefaultBonusAccountId, t.DefaultBonusContraAccountId
                }).ToListAsync(ct);
            var materialIds = items.Select(i => i.MaterialId).Distinct().ToList();
            var cards = await materials.Query().AsNoTracking().Where(m => materialIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
            foreach (var i in items.Where(i => cards.ContainsKey(i.MaterialId)))
            {
                var card = cards[i.MaterialId];
                Guid[] bonus = [i.Bonus, i.BonusContra, i.DefaultBonusAccountId, i.DefaultBonusContraAccountId];
                result[i.Id] = accountId => new LineMaterial(card.Id, LocalName.Of(card.Name, card.LatinName),
                    (bonus.Contains(accountId) ? i.BonusQuantity : i.Quantity) / card.UnitFactor(i.Unit), card.UnitName(i.Unit));
            }
        }
        return result;
    }
}
