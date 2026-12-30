using System.Globalization;
using AlMamoun.Application.Customers;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Reports;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Maintenance;

/// <summary>صيانة البيانات. المصدر: prcEntry_rePost و prcEntry_reNumber و prcReNumberingEntry و prcBillReNumber و prcCorrectChecksNumbers و prcEntry_assignContraAcc و repMissingEntriesNumber.</summary>
public sealed class MaintenanceService(
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    IRepository<MaintenanceLog> logs,
    IRepository<Bill> bills,
    IRepository<Cheque> cheques,
    IRepository<BillType> billTypes,
    IRepository<BillSource> origins,
    IRepository<StoreTransfer> transfers,
    IRepository<AssemblyBill> assemblies,
    IRepository<MaterialRecost> recosts,
    BillLoyalty loyalty,
    ReportLines reportLines,
    StockNames names,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IMaintenanceService
{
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

            var log = MaintenanceLogs.Create(MaintenanceOperation.RebuildBalances, started, currentUser.UserId);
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
                    e => e.BranchId, e => e.Number, _ => last);
            }

            List<(PaymentVoucher Voucher, int Number)> newVouchers = [];
            foreach (var typeId in request.VoucherTypeIds.Distinct())
            {
                var all = vouchers.Query().Where(v => v.TypeId == typeId);
                var last = await all.Where(v => v.Date < from).NextNumberAsync(v => v.Number, ct) - 1;
                newVouchers.AddRange(Renumber(await all.Where(v => v.Date >= from).OrderBy(v => v.Date).ThenBy(v => v.Number).ToListAsync(ct),
                    v => v.BranchId, v => v.Number, _ => last));
            }

            var newBills = await RenumberBillsAsync(request, from, ct);

            List<(Cheque Cheque, int Number)> newCheques = [];
            foreach (var typeId in request.ChequeTypeIds.Distinct())
            {
                // ترقيم الأوراق لكل نمط، لا لكل فرع
                var all = cheques.Query().IgnoreAutoIncludes().Where(c => c.ChequeTypeId == typeId);
                var last = await all.Where(c => c.Date < from).NextNumberAsync(c => c.Number, ct) - 1;
                newCheques.AddRange(Renumber(await all.Where(c => c.Date >= from).OrderBy(c => c.Date).ThenBy(c => c.Number).ToListAsync(ct),
                    _ => Guid.Empty, c => c.Number, _ => last));
            }

            // الرقم فريد في القاعدة، وقد يكون الرقم الجديد ما زال مع مستند آخر. فتأخذ المستندات أرقاماً سالبة أولاً
            foreach (var sign in new[] { -1, 1 })
            {
                newEntries.ForEach(x => x.Entry.ChangeNumber(sign * x.Number));
                newVouchers.ForEach(x => x.Voucher.Update(number: sign * x.Number));
                newBills.ForEach(x => x.Bill.ChangeNumber(sign * x.Number));
                newCheques.ForEach(x => x.Cheque.Update(number: sign * x.Number));
                if (sign < 0)
                    await unitOfWork.SaveChangesAsync(ct);
            }
            await FollowNumbersAsync(newVouchers.Select(x => (x.Voucher.Id, x.Number)).Concat(newBills.Select(x => (x.Bill.Id, x.Number)))
                .Concat(newCheques.Select(x => (x.Cheque.Id, x.Number))).ToDictionary(x => x.Id, x => x.Number),
                newBills.ConvertAll(x => x.Bill), newEntries.ToDictionary(x => x.Entry.Id, x => x.Number), ct);

            await logs.AddAsync(MaintenanceLogs.Create(MaintenanceOperation.Renumber, started, currentUser.UserId, $"FromDate:{from:yyyy-MM-dd}"), ct);
            return new RenumberResult(newEntries.Count, newVouchers.Count, newBills.Count, newCheques.Count);
        }, ct);

    // المصدر: prcBillReNumber. الأصل يعطي أول فاتورة الرقم الأخير نفسه، وفي الترقيم المشترك يرتّب نمطاً بعد نمط لا حسب التاريخ
    private async Task<List<(Bill Bill, int Number)>> RenumberBillsAsync(RenumberRequest request, DateTime from, CancellationToken ct)
    {
        if (request.BillTypeIds.Count == 0)
            return [];
        var types = await billTypes.LoadRequiredAsync(request.BillTypeIds, ct);
        if (request.MergesBillTypes && types.Values.FirstOrDefault(t => t.IsPaired) is { } paired)
            throw new DomainException("RenumberMerge", Messages.RenumberMergeNotAllowed, paired.Name);

        var typeIds = types.Keys.ToHashSet();
        if (types.Values.Any(t => t.IsPaired))
            typeIds.UnionWith(await PairedTypesAsync([.. typeIds], ct));
        var all = bills.Query().IgnoreAutoIncludes().Where(b => typeIds.Contains(b.BillTypeId));
        var last = await all.Where(b => b.Date < from).GroupBy(b => new { b.BillTypeId, b.BranchId })
            .Select(g => new { g.Key.BillTypeId, g.Key.BranchId, Number = g.Max(b => b.Number) }).ToListAsync(ct);
        var chosen = await all.Where(b => b.Date >= from).OrderBy(b => b.Date).ThenBy(b => b.Number).ThenBy(b => b.BillTypeId).ToListAsync(ct);
        return request.MergesBillTypes
            ? Renumber(chosen, b => b.BranchId, b => b.Number, branch => last.Where(x => x.BranchId == branch).Select(x => x.Number).DefaultIfEmpty().Max())
            : Renumber(chosen, b => (b.BillTypeId, b.BranchId), b => b.Number,
                key => last.FirstOrDefault(x => x.BillTypeId == key.BillTypeId && x.BranchId == key.BranchId)?.Number ?? 0);
    }

    /// <summary>أنماط الفواتير المقابلة: للمناقلة رقم واحد على فاتورتيها، وكذلك التجميع وبطاقة التكليف.</summary>
    private async Task<List<Guid>> PairedTypesAsync(List<Guid> typeIds, CancellationToken ct)
    {
        var sets = (await transfers.Query().Select(t => new { A = t.OutBillId, B = t.InBillId }).ToListAsync(ct)).Select(t => new[] { t.A, t.B })
            .Concat((await assemblies.Query().Select(a => new { a.OutBillId, a.InBillId, a.FinalBillId, a.VirtualFinalBillId }).ToListAsync(ct))
                .Select(a => new[] { a.OutBillId, a.InBillId, a.FinalBillId, a.VirtualFinalBillId }))
            .Concat((await recosts.Query().Select(r => new { r.OutBillId, r.InBillId }).ToListAsync(ct)).Select(r => new[] { r.OutBillId, r.InBillId })).ToList();
        var typeOf = await bills.Query().Select(b => new { b.Id, b.BillTypeId }).ToDictionaryAsync(b => b.Id, b => b.BillTypeId, ct);
        return [.. sets.Select(s => s.Where(typeOf.ContainsKey).Select(id => typeOf[id]).ToList()).Where(s => s.Exists(typeIds.Contains)).SelectMany(s => s).Distinct()];
    }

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

    /// <summary>أرقام متتالية لكل مفتاح، تبدأ بعد آخر رقم قبل التاريخ. يعيد ما يتغير رقمه فقط.</summary>
    private static List<(T Document, int Number)> Renumber<T, TKey>(List<T> sorted, Func<T, TKey> keyOf, Func<T, int> numberOf, Func<TKey, int> lastOf) =>
        [.. sorted.GroupBy(keyOf).SelectMany(g =>
            {
                var last = lastOf(g.Key);
                return g.Select((d, i) => (Document: d, Number: last + i + 1));
            }).Where(x => numberOf(x.Document) != x.Number)];

    /// <summary>رقم المستند محفوظ أيضاً في ربطه بالقيد وفي فواتير برنامج النقاط، ورقم القيد في سجل الورقة المالية.</summary>
    private async Task FollowNumbersAsync(
        Dictionary<Guid, int> documents, List<Bill> changedBills, Dictionary<Guid, int> entryNumbers, CancellationToken ct)
    {
        foreach (var ids in documents.Keys.Chunk(1000))
            foreach (var link in await sources.Query().Where(s => ids.Contains(s.SourceId)).ToListAsync(ct))
                link.Update(documents[link.SourceId]);

        foreach (var part in changedBills.Chunk(1000))
        {
            var ids = part.Select(b => b.Id).ToList();
            var linked = (await origins.Query().Where(o => ids.Contains(o.BillId)).Select(o => o.BillId).ToListAsync(ct)).ToHashSet();
            foreach (var bill in part.Where(b => linked.Contains(b.Id)))
                await loyalty.FollowNumberAsync(bill, ct);
        }
        foreach (var ids in entryNumbers.Keys.Chunk(1000))
            foreach (var cheque in await cheques.Query().Where(c => c.History.Any(h => ids.Contains(h.EntryId))).ToListAsync(ct))
                cheque.ChangeEntryNumbers(entryNumbers);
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

    private static void AddItems(MaintenanceLog log, BalanceCheck corrected)
    {
        foreach (var d in corrected.Accounts)
            log.Add(MaintenanceSeverity.Corrected, d.Id, MaintenanceLogs.AccountSource, string.Create(CultureInfo.InvariantCulture,
                $"{d.Code}-{d.Name} debit {d.CorrectDebit}:{d.StoredDebit} credit {d.CorrectCredit}:{d.StoredCredit}"));
    }
}
