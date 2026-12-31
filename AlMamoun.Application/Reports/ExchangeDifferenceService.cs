using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// فروق أسعار الصرف وقيدها. المصدر: repCurRatio. الأصل يحسب رصيد مدة، وهنا الرصيد كله حتى اليوم المطلوب، لأن الفرق على ما بقي في الحساب.
/// </summary>
public sealed class ExchangeDifferenceService(
    IRepository<Account> accounts,
    IRepository<Currency> allCurrencies,
    EntryLines lines,
    AccountTrees trees,
    StockNames names,
    CurrencyService currencies,
    JournalEntryService journalEntries,
    IUnitOfWork unitOfWork) : IExchangeDifferenceService
{
    public async Task<IReadOnlyList<ExchangeDifferenceRow>> GetAsync(ExchangeDifferenceFilter f, CancellationToken ct = default)
    {
        var until = (f.Until ?? DateTime.Today).Date;
        var baseId = (await currencies.ResolveAsync(null, null, until, ct)).Id;
        var codeOf = await allCurrencies.Query().ToDictionaryAsync(c => c.Id, c => c.Code, ct);
        var wanted = (await trees.LoadAsync(ct, everything: true)).Walk(f.AccountId).Select(p => p.Card)
            .Where(c => c.CurrencyId != baseId && codeOf.ContainsKey(c.CurrencyId) && (f.CurrencyId is null || c.CurrencyId == f.CurrencyId)).ToList();
        var toOwn = new Dictionary<Guid, (Func<decimal, Guid, decimal, DateTime, decimal> Convert, decimal Rate)>();
        foreach (var id in wanted.Select(c => c.CurrencyId).Distinct())
            toOwn[id] = (await currencies.ConverterAsync(id, ct), (await currencies.ResolveAsync(id, null, until, ct)).Rate);

        var ids = wanted.ConvertAll(c => c.Id);
        var filter = new EntryReportFilter { To = until, CostCenterId = f.CostCenterId, BranchId = f.BranchId, Posting = f.Posting };
        var rows = (await EntryLines.Within(await lines.SelectAsync(filter, ct, reading: EntryReading.Everything), filter).Where(r => ids.Contains(r.Line.AccountId))
                .Select(r => new { r.Line, r.EntryId, r.EntryNumber }).ToListAsync(ct)).ToLookup(r => r.Line.AccountId);
        var centers = await names.LoadAsync(StockDimension.CostCenter, ct);
        return [.. wanted.SelectMany(card => rows[card.Id].GroupBy(r => f.PerCostCenter ? r.Line.CostCenterId : Guid.Empty).Select(g =>
            {
                var (convert, rate) = toOwn[card.CurrencyId];
                var own = g.Select(r => (Row: r, Amount: convert(r.Line.Debit - r.Line.Credit, r.Line.CurrencyId, r.Line.CurrencyRate, r.Line.Date))).ToList();
                var (debit, credit, balance) = (g.Sum(r => r.Line.Debit), g.Sum(r => r.Line.Credit), own.Sum(o => o.Amount));
                return new ExchangeDifferenceRow(card.Id, card.Code, card.Name, g.Key, StockReportService.NameOf(centers, g.Key), card.CurrencyId, codeOf[card.CurrencyId], debit, credit,
                    balance, rate, ExchangeDifference.Of(debit - credit, balance, rate), !f.WithLines ? [] : [.. own.OrderBy(o => o.Row.Line.Date).ThenBy(o => o.Row.EntryNumber)
                        .Select(o => new ExchangeDifferenceLine(o.Row.EntryId, o.Row.EntryNumber, o.Row.Line.Date, o.Row.Line.Debit, o.Row.Line.Credit, o.Amount,
                            ExchangeDifference.Of(o.Row.Line.Debit - o.Row.Line.Credit, o.Amount, rate)))]);
            }).OrderBy(r => r.CostCenterName, StringComparer.CurrentCulture))
            .Where(r => f.ShowAll || Math.Abs(r.Difference) > Tolerance.Price)];
    }

    public Task<SaveResult> CreateEntryAsync(ExchangeDifferenceEntryRequest r, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            foreach (var id in new[] { r.ProfitAccountId, r.LossAccountId })
                (await accounts.GetRequiredAsync(id, ct)).EnsureAcceptsEntries();
            var found = (await GetAsync(r with { ShowAll = false, WithLines = false }, ct)).Where(x => x.AccountId != r.ProfitAccountId && x.AccountId != r.LossAccountId).ToList();
            if (found.Count == 0)
                throw new DomainException("ExchangeDifferencesEmpty", Messages.ExchangeDifferencesEmpty);

            var notes = r.Notes ?? Messages.NoteExchangeDifferences;
            var entryLines = found.ConvertAll(x => ToLine(x.AccountId, x.Difference / ExchangeDifference.NeutralRate, ContraOf(x), x.CostCenterId)
                with { CurrencyId = x.CurrencyId, CurrencyRate = ExchangeDifference.NeutralRate });
            entryLines.AddRange(found.GroupBy(x => (Account: ContraOf(x), x.CostCenterId, IsProfit: x.Difference > 0))
                .Select(g => ToLine(g.Key.Account, -g.Sum(x => x.Difference), null, g.Key.CostCenterId)));
            return await journalEntries.AddAsync(new JournalEntryRequest
            {
                Date = (r.Until ?? DateTime.Today).Date, Notes = notes, BranchId = r.BranchId, Post = r.Post, Lines = entryLines
            }, ct);

            Guid ContraOf(ExchangeDifferenceRow x) => x.Difference > 0 ? r.ProfitAccountId : r.LossAccountId;

            EntryLineRequest ToLine(Guid accountId, decimal amount, Guid? contraId, Guid costCenterId) => new()
            {
                AccountId = accountId, Debit = Math.Max(amount, 0), Credit = Math.Max(-amount, 0), ContraAccountId = contraId, Notes = notes,
                CostCenterId = costCenterId != Guid.Empty ? costCenterId : r.CostCenterId
            };
        }, ct);
}
