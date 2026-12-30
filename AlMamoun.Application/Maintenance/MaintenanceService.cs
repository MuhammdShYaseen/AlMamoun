using System.Globalization;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Reports;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Maintenance;

/// <summary>صيانة البيانات. المصدر: prcEntry_rePost و prcEntry_reNumber و prcEntry_assignContraAcc و repMissingEntriesNumber.</summary>
public sealed class MaintenanceService(
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    IRepository<MaintenanceLog> logs,
    IRepository<Bill> bills,
    IRepository<Cheque> cheques,
    ReportLines reportLines,
    StockNames names,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IMaintenanceService
{
    // القيم نفسها التي يكتبها البرنامج الأصلي في سجل الصيانة
    private const int RebuildBalances = 7;
    private const int RenumberDocuments = 16;
    private const int AccountSource = 0x10017000;
    private const byte Corrected = 2;
    private const string Completed = "3";

    public async Task<BalanceCheck> CheckBalancesAsync(CancellationToken ct = default) =>
        Compare(await accounts.Query().AsNoTracking().ToDictionaryAsync(a => a.Id, ct),
            await costCenters.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct), await SumAsync(ct));

    public Task<BalanceCheck> RebuildBalancesAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var allAccounts = await accounts.Query().ToDictionaryAsync(a => a.Id, ct);
            var allCostCenters = await costCenters.Query().ToDictionaryAsync(c => c.Id, ct);
            var wrong = Compare(allAccounts, allCostCenters, await SumAsync(ct));

            foreach (var d in wrong.Accounts)
                allAccounts[d.Id].CorrectBalance(d.CorrectDebit, d.CorrectCredit);
            foreach (var d in wrong.CostCenters)
                allCostCenters[d.Id].CorrectBalance(d.CorrectDebit, d.CorrectCredit);

            var log = CreateLog(RebuildBalances, started);
            AddItems(log, wrong);
            await logs.AddAsync(log, ct);
            return wrong;
        }, ct);

    public Task<RenumberResult> RenumberAsync(RenumberRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var from = request.From.Date;

            List<(JournalEntry Entry, int Number)> newEntries = [];
            if (request.JournalEntries)
            {
                var all = entries.Query().IgnoreAutoIncludes();
                var last = await all.Where(e => e.Date < from).NextNumberAsync(e => e.Number, ct) - 1;
                newEntries = Renumber(await all.Where(e => e.Date >= from).OrderBy(e => e.Date).ThenBy(e => e.Number).ToListAsync(ct),
                    e => e.BranchId, e => e.Number, last);
            }

            List<(PaymentVoucher Voucher, int Number)> newVouchers = [];
            foreach (var typeId in request.VoucherTypeIds.Distinct())
            {
                var all = vouchers.Query().Where(v => v.TypeId == typeId);
                var last = await all.Where(v => v.Date < from).NextNumberAsync(v => v.Number, ct) - 1;
                newVouchers.AddRange(Renumber(await all.Where(v => v.Date >= from).OrderBy(v => v.Date).ThenBy(v => v.Number).ToListAsync(ct),
                    v => v.BranchId, v => v.Number, last));
            }

            // الرقم فريد في القاعدة، وقد يكون الرقم الجديد ما زال مع مستند آخر. فتأخذ المستندات أرقاماً سالبة أولاً
            foreach (var (entry, number) in newEntries)
                entry.ChangeNumber(-number);
            foreach (var (voucher, number) in newVouchers)
                voucher.Update(number: -number);
            await unitOfWork.SaveChangesAsync(ct);

            foreach (var (entry, number) in newEntries)
                entry.ChangeNumber(number);
            foreach (var (voucher, number) in newVouchers)
                voucher.Update(number: number);
            await UpdateSourceNumbersAsync(newVouchers, request.VoucherTypeIds, ct);

            await logs.AddAsync(CreateLog(RenumberDocuments, started), ct);
            return new RenumberResult(newEntries.Count, newVouchers.Count);
        }, ct);

    public Task<int> AssignContraAccountsAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
            (await entries.Query().Where(e => e.Lines.Any(l => l.ContraAccountId == Guid.Empty)).ToListAsync(ct))
                .Sum(e => e.AssignContraAccounts(matchAmounts: false)), ct);

    public async Task<IReadOnlyList<MissingNumbers>> GetMissingNumbersAsync(IReadOnlyCollection<Guid>? typeIds = null, int from = 1, CancellationToken ct = default)
    {
        var (documents, papers) = await reportLines.TypeNamesAsync(ct);
        var branches = await names.LoadAsync(StockDimension.Branch, ct);
        var numbers = (await entries.Query().Select(e => new { e.BranchId, e.Number }).ToListAsync(ct)).Select(e => new { TypeId = Guid.Empty, e.BranchId, e.Number })
            .Concat(await bills.Query().Select(b => new { TypeId = b.BillTypeId, b.BranchId, b.Number }).ToListAsync(ct))
            .Concat(await vouchers.Query().Select(v => new { v.TypeId, v.BranchId, v.Number }).ToListAsync(ct))
            .Concat(await cheques.Query().Select(c => new { TypeId = c.ChequeTypeId, c.BranchId, c.Number }).ToListAsync(ct));
        return [.. numbers.Where(n => n.Number >= from && (typeIds is not { Count: > 0 } || typeIds.Contains(n.TypeId))).GroupBy(n => (n.TypeId, n.BranchId)).SelectMany(g =>
            {
                var typeName = g.Key.TypeId == Guid.Empty ? Messages.Entity_JournalEntry : documents.GetValueOrDefault(g.Key.TypeId) ?? papers.GetValueOrDefault(g.Key.TypeId, "");
                var sorted = g.Select(n => n.Number).Distinct().Order().Prepend(from - 1).ToList();
                return sorted.Zip(sorted.Skip(1)).Where(p => p.Second > p.First + 1)
                    .Select(p => new MissingNumbers(g.Key.TypeId, typeName, g.Key.BranchId, StockReportService.NameOf(branches, g.Key.BranchId), p.First + 1, p.Second - 1));
            }).OrderBy(m => m.TypeName, StringComparer.CurrentCulture).ThenBy(m => m.BranchName, StringComparer.CurrentCulture).ThenBy(m => m.From)];
    }

    /// <summary>أرقام متتالية في كل فرع، تبدأ بعد آخر رقم قبل التاريخ. يعيد ما يتغير رقمه فقط.</summary>
    private static List<(T Document, int Number)> Renumber<T>(List<T> sorted, Func<T, Guid> branchOf, Func<T, int> numberOf, int last) =>
        [.. sorted.GroupBy(branchOf).SelectMany(g => g.Select((d, i) => (Document: d, Number: last + i + 1)))
            .Where(x => numberOf(x.Document) != x.Number)];

    /// <summary>رقم السند محفوظ أيضاً في ربطه بالقيد.</summary>
    private async Task UpdateSourceNumbersAsync(
        List<(PaymentVoucher Voucher, int Number)> changed, IReadOnlyList<Guid> typeIds, CancellationToken ct)
    {
        if (changed.Count == 0)
            return;
        var ofTypes = vouchers.Query().Where(v => typeIds.Contains(v.TypeId));
        var links = await sources.Query().Where(s => s.SourceType == JournalEntrySourceType.PaymentVoucher)
            .Where(s => ofTypes.Any(v => v.Id == s.SourceId)).ToListAsync(ct);
        var numbers = changed.ToDictionary(c => c.Voucher.Id, c => c.Number);
        foreach (var link in links)
            if (numbers.TryGetValue(link.SourceId, out var number))
                link.Update(number);
    }

    private async Task<(List<(Guid, decimal, decimal)> Accounts, List<(Guid, decimal, decimal)> CostCenters)> SumAsync(CancellationToken ct)
    {
        var posted = entries.Query().Where(e => e.IsPosted);
        return (await posted.SumByAccountAsync(ct), await posted.SumByCostCenterAsync(ct));
    }

    private static BalanceCheck Compare(
        Dictionary<Guid, Account> accounts, Dictionary<Guid, CostCenter> costCenters,
        (List<(Guid, decimal, decimal)> Accounts, List<(Guid, decimal, decimal)> CostCenters) sums)
    {
        var accountTotals = Hierarchy.SumWithParents(sums.Accounts, id => accounts.GetValueOrDefault(id)?.ParentId);
        var costCenterTotals = Hierarchy.SumWithParents(sums.CostCenters, id => costCenters.GetValueOrDefault(id)?.ParentId);
        return new BalanceCheck(
            Differences(accounts.Values, a => (a.Debit, a.Credit), accountTotals),
            Differences(costCenters.Values, c => (c.Debit, c.Credit), costCenterTotals));
    }

    private static List<BalanceDifference> Differences<TCard>(
        IEnumerable<TCard> cards, Func<TCard, (decimal Debit, decimal Credit)> stored,
        Dictionary<Guid, (decimal Debit, decimal Credit)> totals) where TCard : CardEntity =>
        [.. from card in cards
            let old = stored(card)
            let correct = totals.GetValueOrDefault(card.Id)
            where Math.Abs(old.Debit - correct.Debit) > Tolerance.Price || Math.Abs(old.Credit - correct.Credit) > Tolerance.Price
            orderby card.Code
            select new BalanceDifference(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName),
                old.Debit, old.Credit, correct.Debit, correct.Credit)];

    private MaintenanceLog CreateLog(int operation, DateTime started)
    {
        var log = new MaintenanceLog();
        log.Update(startLogTime: started, endLogTime: DateTime.Now, sequenceNumber: operation,
            userId: currentUser.UserId, computer: Environment.MachineName, closeReason: Completed);
        return log;
    }

    private static void AddItems(MaintenanceLog log, BalanceCheck corrected)
    {
        foreach (var d in corrected.Accounts)
        {
            var item = new MaintenanceLogItem();
            item.Update(severity: Corrected, logTime: DateTime.Now, errorSourceId1: d.Id, errorSourceType1: AccountSource,
                notes: string.Create(CultureInfo.InvariantCulture,
                    $"{d.Code}-{d.Name} debit {d.CorrectDebit}:{d.StoredDebit} credit {d.CorrectCredit}:{d.StoredCredit}"));
            log.AddItem(item);
        }
    }
}
