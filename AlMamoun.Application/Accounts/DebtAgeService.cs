using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Accounts;

/// <summary>أعمار الديون. المصدر: repGetAges_ce.</summary>
public sealed class DebtAgeService(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<DebtAge> ages,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<Customer> customers,
    CurrencyService currencies,
    ConditionFilter conditions,
    CardAccess access,
    DocumentAccess documents,
    CardScope scope) : IDebtAgeService
{
    /// <summary>سطر قيد، أو جزء من سطر افتتاحي له أعمار من الملف السابق.</summary>
    /// <param name="Amount">بعملة النتيجة.</param>
    private sealed record Part(JournalEntryLine Line, Guid EntryId, int EntryNumber, DateTime Date, decimal Amount, bool IsTransferred)
    {
        public bool IsDebit => Line.Debit > 0;
    }

    public async Task<IReadOnlyList<DebtAgeRow>> GetAsync(DebtAgeFilter filter, CancellationToken ct = default)
    {
        var until = (filter.Until ?? DateTime.Today).Date;
        var next = until.AddDays(1);
        var selectedEntries = (await documents.VisibleAsync(entries.Query(), ct)).AsNoTracking().Where(e => e.IsPosted && (filter.BranchId == null || e.BranchId == filter.BranchId));
        if (filter.TypeIds is { Count: > 0 } typeIds)
            selectedEntries = selectedEntries.Where(e => typeIds.Contains(e.JournalEntryTypeId));
        var lines = selectedEntries.SelectMany(e => e.Lines, (e, l) => new { EntryId = e.Id, EntryNumber = e.Number, Line = l })
            .Where(x => x.Line.Date < next && (x.Line.Debit > 0 || x.Line.Credit > 0));
        var limit = await access.LimitAsync(PermissionSubject.Account, PermissionOperation.Browse, ct);
        if (limit != int.MaxValue)
            lines = lines.Where(x => accounts.Query().Any(a => a.Id == x.Line.AccountId && a.Security <= limit));
        if (filter.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            lines = lines.Where(x => accountIds.Contains(x.Line.AccountId));
        }
        if (filter.CostCenterId is { } costCenterId)
        {
            var centerIds = await scope.OfCostCenterAsync(costCenterId, ct);
            lines = lines.Where(x => centerIds.Contains(x.Line.CostCenterId));
        }
        var selected = await conditions.ApplyAsync(customers.Query(), filter.CustomerConditionId, ct);
        if (filter.CustomersOnly || filter.CustomerConditionId is not null)
            lines = lines.Where(x => selected.Any(c => c.AccountId == x.Line.AccountId));

        var agesOf = (await (from a in ages.Query().AsNoTracking() where a.Type == DebtAgeType.EntryLine && lines.Any(x => x.Line.Id == a.ReferenceId) select a)
            .ToListAsync(ct)).ToLookup(a => a.ReferenceId);
        var convert = await currencies.ConverterAsync(filter.CurrencyId, ct);
        var parts = (await lines.ToListAsync(ct)).SelectMany(x =>
        {
            var line = x.Line;
            // المصدر: السطر الذي له أعمار تحل أعماره محله
            return agesOf.Contains(line.Id)
                ? agesOf[line.Id].Select(a => new Part(line, x.EntryId, x.EntryNumber, a.Date, convert(a.Value, a.CurrencyId, a.CurrencyRate, a.Date), true))
                : [new Part(line, x.EntryId, x.EntryNumber, line.Date, convert(line.Debit + line.Credit, line.CurrencyId, line.CurrencyRate, line.Date), false)];
        });

        var open = new List<(Guid AccountId, Guid CenterId, bool IsReceivable, List<(Part Debt, decimal Remaining)> Debts)>();
        foreach (var group in parts.GroupBy(p => (p.Line.AccountId, CenterId: filter.ByCostCenter ? p.Line.CostCenterId : Guid.Empty)))
            foreach (var isDebit in new[] { true, false }.Where(side => filter.IsReceivable is null || filter.IsReceivable == side))
            {
                var debts = group.Where(p => p.IsDebit == isDebit).OrderBy(p => p.Date).ThenBy(p => p.EntryNumber).ThenBy(p => p.Line.Number);
                if (DebtAging.Open(debts, d => d.Amount, group.Where(p => p.IsDebit != isDebit).Sum(p => p.Amount)) is { Count: > 0 } found)
                    open.Add((group.Key.AccountId, group.Key.CenterId, isDebit, found));
            }

        var cards = await accounts.Query().Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, ct);
        var owners = (await selected.Where(c => c.AccountId != Guid.Empty).OrderBy(c => c.Number)
            .Select(c => new { c.Id, c.AccountId, c.CustomerName }).ToListAsync(ct)).ToLookup(c => c.AccountId);
        var centers = !filter.ByCostCenter ? [] : await costCenters.Query().Select(c => new { c.Id, c.Name, c.LatinName })
            .ToDictionaryAsync(c => c.Id, c => LocalName.Of(c.Name, c.LatinName), ct);
        var sourceOf = !filter.WithDebts ? [] : (await sources.Query().AsNoTracking().Where(s => lines.Any(x => x.EntryId == s.JournalEntryId)).ToListAsync(ct))
            .DistinctBy(s => s.JournalEntryId).ToDictionary(s => s.JournalEntryId);

        return [.. open.Select(o =>
        {
            var card = cards.GetValueOrDefault(o.AccountId);
            var customer = owners[o.AccountId].FirstOrDefault();
            return new DebtAgeRow(o.AccountId, card?.Code ?? "", card is null ? "" : LocalName.Of(card.Name, card.LatinName), customer?.Id ?? Guid.Empty,
                customer?.CustomerName ?? "", filter.ByCostCenter ? o.CenterId : null, filter.ByCostCenter ? centers.GetValueOrDefault(o.CenterId, "") : null,
                o.IsReceivable, o.Debts.Sum(d => d.Remaining),
                DebtAging.ByPeriod(o.Debts.Select(d => (DebtAging.AgeOf(d.Debt.Date, until), d.Remaining)), filter.PeriodCount, filter.PeriodDays),
                filter.WithDebts ? o.Debts.ConvertAll(d => ToItem(d.Debt, d.Remaining)) : []);
        }).OrderByDescending(r => r.IsReceivable).ThenBy(r => r.AccountCode, StringComparer.Ordinal).ThenBy(r => r.CostCenterName, StringComparer.CurrentCulture)];

        DebtAgeItem ToItem(Part p, decimal remaining)
        {
            var source = sourceOf.GetValueOrDefault(p.EntryId);
            return new DebtAgeItem(p.Line.Id, p.EntryId, p.EntryNumber, p.Date, DebtAging.AgeOf(p.Date, until), p.Amount, remaining, p.IsTransferred,
                p.Line.CostCenterId, source?.SourceType ?? JournalEntrySourceType.None, source?.SourceId ?? Guid.Empty, source?.SourceNumber ?? 0, p.Line.Notes);
        }
    }
}
