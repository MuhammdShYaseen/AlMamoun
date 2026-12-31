using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// تقريب الأرصدة وتصفير الصغير منها. المصدر: repCustBalRound. الأصل يحسب رصيد مدة، فقد يقرّب ما ليس رصيداً، وهنا الرصيد كله حتى اليوم المطلوب.
/// </summary>
public sealed class AccountRoundingService(
    IRepository<Account> accounts,
    EntryLines lines,
    ReportCustomers cards,
    StockNames names,
    AccountTrees trees,
    CurrencyService currencies,
    BranchAccess branches,
    JournalEntryService journalEntries,
    IUnitOfWork unitOfWork) : IAccountRoundingService
{
    public async Task<IReadOnlyList<AccountRoundingRow>> PreviewAsync(AccountRoundingFilter f, CancellationToken ct = default)
    {
        BalanceRounding.EnsureAmount(f.Amount);
        var tree = await trees.LoadAsync(ct, everything: true);
        var customerOf = (await cards.LoadAsync(await cards.SelectAsync(null, null, f.CustomerConditionId, ct, everything: true), ct)).DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId);
        var customersOnly = !f.AllAccounts || f.CustomerConditionId is not null;
        var wanted = tree.Walk(f.AccountId).Where(p => p.IsLeaf && (!customersOnly || customerOf.ContainsKey(p.Card.Id))).Select(p => p.Card).ToList();
        if (f.OwnCurrencyOnly)
        {
            var currencyId = f.CurrencyId is { } id && id != Guid.Empty ? id : (await currencies.ResolveAsync(null, null, DateTime.Today, ct)).Item1;
            wanted = wanted.FindAll(c => c.CurrencyId == currencyId);
        }

        var branchId = await branches.ResolveAsync(f.BranchId, Guid.Empty, ct);
        var until = EntryLines.NextDay(f.Until ?? DateTime.Today);
        var rows = await lines.SelectAsync(new EntryReportFilter { CostCenterId = f.CostCenterId, BranchId = branchId == Guid.Empty ? null : branchId }, ct, reading: EntryReading.Everything);
        var sums = (await EntryLines.SumAsync(rows.Where(r => r.Line.Date < until), ct)).ToLookup(s => s.AccountId);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var centers = await names.LoadAsync(StockDimension.CostCenter, ct);
        return [.. wanted.SelectMany(card => sums[card.Id].GroupBy(s => f.PerCostCenter ? s.CostCenterId : Guid.Empty).Select(g =>
            {
                var balance = g.Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date));
                var target = f.Operation != RoundingOperation.Settle ? BalanceRounding.Round(balance, f.Amount, f.Direction) : BalanceRounding.IsSettled(balance, f.Amount) ? 0 : balance;
                var customer = customerOf.GetValueOrDefault(card.Id);
                return new AccountRoundingRow(card.Id, card.Code, card.Name, customer?.Id ?? Guid.Empty, customer?.Name ?? "", g.Key, StockReportService.NameOf(centers, g.Key), balance, target);
            }).OrderBy(r => r.CostCenterName, StringComparer.CurrentCulture))
            .Where(r => Math.Abs(r.Difference) > Tolerance.Price && (f.Side == BalanceSide.Both || f.Side == BalanceSide.Debit == r.Balance > 0))];
    }

    public Task<SaveResult> CreateEntryAsync(RoundingEntryRequest r, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            (await accounts.GetRequiredAsync(r.ContraAccountId, ct)).EnsureAcceptsEntries();
            var changed = (await PreviewAsync(r, ct)).Where(x => x.AccountId != r.ContraAccountId).ToList();
            if (changed.Count == 0)
                throw new DomainException("RoundingEmpty", Messages.RoundingEmpty);
            var notes = r.Notes ?? (r.Operation == RoundingOperation.Settle ? Messages.NoteBalanceSettlement : Messages.NoteRounding);
            var entryLines = new List<EntryLineRequest>();
            foreach (var x in changed)
            {
                entryLines.Add(ToLine(x.AccountId, x.Difference, r.ContraAccountId, x.CostCenterId));
                if (r.ContraPerAccount)
                    entryLines.Add(ToLine(r.ContraAccountId, -x.Difference, x.AccountId, x.CostCenterId));
            }
            var total = changed.Sum(x => x.Difference);
            if (!r.ContraPerAccount && Math.Abs(total) > Tolerance.Price)
                entryLines.Add(ToLine(r.ContraAccountId, -total, null, Guid.Empty));
            return await journalEntries.AddAsync(new JournalEntryRequest
            {
                Date = (r.Until ?? DateTime.Today).Date, Notes = notes, CurrencyId = r.CurrencyId, BranchId = r.BranchId, Post = r.Post, Lines = entryLines
            }, ct);

            EntryLineRequest ToLine(Guid accountId, decimal amount, Guid? contraId, Guid costCenterId) => new()
            {
                AccountId = accountId, Debit = Math.Max(amount, 0), Credit = Math.Max(-amount, 0), ContraAccountId = contraId, Notes = notes,
                CostCenterId = costCenterId == Guid.Empty ? null : costCenterId
            };
        }, ct);
}
