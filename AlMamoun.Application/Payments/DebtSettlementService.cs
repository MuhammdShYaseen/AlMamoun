using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Cheques;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Payments;

/// <summary>
/// ربط الدفعات بالديون. المصدر: repBillPayment_Debt و repBillPayment_Pay و repBillPayment_DebtPay و prcEntry_ConnectDebtPay و prcEntry_AutoDebtPay.
/// دفعات الطلبيات تُربط من OrderPaymentService، ولا تدخل في الربط الآلي هنا: الأصل يُدخلها فتأخذ الدفعات قبل الفواتير المولّدة منها.
/// </summary>
public sealed class DebtSettlementService(
    IRepository<DebtSettlement> settlements,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Account> accounts,
    IRepository<Bill> bills,
    IRepository<PaymentTerm> terms,
    IRepository<Cheque> cheques,
    IRepository<Currency> currencies,
    IRepository<CurrencyRate> rates,
    CardScope scope,
    DebtLinks links,
    IRepository<BillType> billTypes,
    DocumentAccess access,
    CardAccess cards,
    IUnitOfWork unitOfWork) : IDebtSettlementService
{
    /// <summary>سطر قيد مع رأس قيده.</summary>
    private sealed class Row
    {
        public required JournalEntryLine Line { get; init; }
        public required Guid EntryId { get; init; }
        public required int EntryNumber { get; init; }
        public required bool IsPosted { get; init; }
        public required Guid BranchId { get; init; }
        public required Guid TypeId { get; init; }
    }

    /// <param name="Settled">ما رُبط منه بالعملة الأساسية، ديناً كان في الربط أو دفعة.</param>
    private sealed record Loaded(Row Row, decimal Settled, JournalEntrySource? Source)
    {
        public JournalEntryLine Line => Row.Line;
        public bool IsDebit => Line.Debit > 0;
        public decimal Amount => Line.Debit + Line.Credit;
        public Guid BillId => Source?.SourceType == JournalEntrySourceType.Bill ? Source.SourceId : Guid.Empty;
    }

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<DebtLineResponse>> GetLinesAsync(DebtLineFilter filter, CancellationToken ct = default)
    {
        var query = await SelectAsync(filter.AccountId, filter.From, filter.To, filter.CostCenterId, ct);
        if (filter.IsDebit is { } isDebit)
            query = query.Where(r => isDebit ? r.Line.Debit > 0 : r.Line.Credit > 0);
        if (filter.BranchId is { } branchId)
            query = query.Where(r => r.BranchId == branchId);
        if (filter.TypeId is { } typeId)
            query = query.Where(r => r.TypeId == typeId);
        if (filter.IsPosted is { } isPosted)
            query = query.Where(r => r.IsPosted == isPosted);
        var states = filter.States is { Count: > 0 } wanted ? wanted : [SettlementState.Open, SettlementState.Partial];
        var loaded = (await LoadAsync(query, ct)).FindAll(l => states.Contains(StateOf(l)));
        var target = filter.CurrencyId is { } currencyId && currencyId != Guid.Empty ? await currencies.GetRequiredAsync(currencyId, ct) : null;
        return await ToResponsesAsync(loaded, target, ct);
    }

    public async Task<IReadOnlyList<SettlementResponse>> GetByLineAsync(Guid lineId, CancellationToken ct = default) =>
        await ToResponsesAsync(await (await VisibleAsync(settlements.Query().AsNoTracking().Where(s => s.DebtLineId == lineId || s.PaymentLineId == lineId), ct)).ToListAsync(ct), ct);

    // المصدر: prcGetBillPayments و prcIsBillPaymentExists
    public async Task<BillPaymentsResponse> GetByBillAsync(Guid billId, CancellationToken ct = default)
    {
        var bill = await GetBillAsync(billId, ct);
        var entryIds = sources.Query().Where(s => s.SourceId == billId && s.SourceType == JournalEntrySourceType.Bill).Select(s => s.JournalEntryId);
        var accountId = bill.CustomerAccountId;
        var loaded = await LoadAsync(Rows().Where(r => entryIds.Contains(r.EntryId) && r.Line.AccountId == accountId), ct);
        var ids = loaded.ConvertAll(l => l.Line.Id);
        var rows = await settlements.Query().AsNoTracking().Where(s => ids.Contains(s.DebtLineId) || ids.Contains(s.PaymentLineId)).ToListAsync(ct);

        var net = loaded.Sum(l => l.Line.Debit - l.Line.Credit);
        var direction = net < 0 ? -1 : 1;
        var sideOf = loaded.ToDictionary(l => l.Line.Id, l => l.IsDebit ? direction : -direction);
        // ما رُبط داخل القيد نفسه، كالدفعة الأولى، محسوب في صافيه
        var settled = rows.Where(s => sideOf.ContainsKey(s.DebtLineId) != sideOf.ContainsKey(s.PaymentLineId))
            .Sum(s => sideOf.TryGetValue(s.DebtLineId, out var side) ? side * s.Value : sideOf[s.PaymentLineId] * s.TakenFromPayment);
        return new BillPaymentsResponse(bill.Id, bill.Number, accountId, loaded.Count > 0, bill.NetTotal, bill.FirstPayment, net * direction, settled,
            await ToResponsesAsync(loaded, null, ct), await ToResponsesAsync([.. await (await VisibleAsync(
                settlements.Query().AsNoTracking().Where(s => ids.Contains(s.DebtLineId) || ids.Contains(s.PaymentLineId)), ct)).ToListAsync(ct)], ct));
    }

    // ── الربط ────────────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(SettlementRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Guid[] ids = [request.DebtLineId, request.PaymentLineId];
            var loaded = await LoadAsync((await VisibleAsync(ct)).Where(r => ids.Contains(r.Line.Id)), ct);
            var debt = Find(request.DebtLineId);
            var payment = Find(request.PaymentLineId);
            if (debt.Line.AccountId != payment.Line.AccountId)
                throw new DomainException("SettlementAccounts", Messages.SettlementAccounts);
            if (debt.IsDebit == payment.IsDebit)
                throw new DomainException("SettlementSides", Messages.SettlementSides);
            var toDebtLine = await DebtLinesAsync([debt.Line.AccountId], ct);
            var settlement = DebtSettlement.Match(toDebtLine(debt), toDebtLine(payment), request.Value)
                ?? throw new DomainException("SettlementNothingLeft", Messages.SettlementNothingLeft);
            await settlements.AddAsync(settlement, ct);
            return settlement.Id;

            Loaded Find(Guid id) => loaded.Find(l => l.Line.Id == id) ?? throw RepositoryExtensions.NotFound<JournalEntry>();
        }, ct);

    public Task<AutoSettlementResult> SettleAutomaticallyAsync(AutoSettlementRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var loaded = await LoadAsync(await SelectAsync(request.AccountId, request.From, request.To, request.CostCenterId, ct), ct);
            var toDebtLine = await DebtLinesAsync(loaded.Select(l => l.Line.AccountId), ct);
            var created = new List<DebtSettlement>();
            foreach (var account in loaded.GroupBy(l => l.Line.AccountId))
                created.AddRange(DebtSettlement.MatchInOrder(
                    [.. account.Where(l => l.IsDebit == request.IsDebit).Select(toDebtLine)],
                    [.. account.Where(l => l.IsDebit != request.IsDebit).Select(toDebtLine)]));
            await settlements.AddRangeAsync(created, ct);
            return new AutoSettlementResult(created.Count, created.Sum(s => s.Value));
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            settlements.Remove(await (await VisibleAsync(settlements.Query().Where(s => s.Id == id), ct)).FirstOrDefaultAsync(ct)
                ?? throw RepositoryExtensions.NotFound<DebtSettlement>());
            return true;
        }, ct);

    public Task<int> DeleteByBillAsync(Guid billId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await GetBillAsync(billId, ct);
            return await links.RemoveByBillAsync(billId, ct);
        }, ct);

    // المصدر: prcDeletePayBills
    public Task<int> DeleteByAccountAsync(Guid accountId, bool isDebit, Guid? costCenterId = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await cards.EnsureAsync(PermissionSubject.Account, PermissionOperation.Browse, await accounts.GetRequiredAsync(accountId, ct), ct);
            var lines = (await VisibleAsync(ct)).Where(r => r.Line.AccountId == accountId && (isDebit ? r.Line.Debit > 0 : r.Line.Credit > 0));
            if (costCenterId is { } center && center != Guid.Empty)
            {
                var centers = await scope.OfCostCenterAsync(center, ct);
                lines = lines.Where(r => centers.Contains(r.Line.CostCenterId));
            }
            var rows = await settlements.Query().Where(s => lines.Any(r => r.Line.Id == s.DebtLineId || r.Line.Id == s.PaymentLineId)).ToListAsync(ct);
            settlements.RemoveRange(rows);
            return rows.Count;
        }, ct);

    // ── لدفعات الطلبيات ──────────────────────────────────────────────────────

    /// <summary>سطر قيد وما بقي منه. الفارغ معرّفه غير موجود.</summary>
    internal async Task<(DebtLine Line, bool IsDebit, Guid AccountId)> GetOpenLineAsync(Guid lineId, CancellationToken ct)
    {
        var found = (await LoadAsync((await VisibleAsync(ct)).Where(r => r.Line.Id == lineId), ct)).FirstOrDefault() ?? throw RepositoryExtensions.NotFound<JournalEntry>();
        return ((await DebtLinesAsync([found.Line.AccountId], ct))(found), found.IsDebit, found.Line.AccountId);
    }

    /// <summary>أسطر الحساب في إحدى جهتيه، الأقدم أولاً، وما بقي من كل منها.</summary>
    internal async Task<List<DebtLine>> GetOpenLinesAsync(Guid accountId, bool isDebit, CancellationToken ct)
    {
        var loaded = await LoadAsync((await VisibleAsync(ct)).Where(r => r.Line.AccountId == accountId && (isDebit ? r.Line.Debit > 0 : r.Line.Credit > 0)), ct);
        var toDebtLine = await DebtLinesAsync([accountId], ct);
        return [.. loaded.Select(toDebtLine).Where(l => l.IsOpen)];
    }

    /// <summary>عملة حساب الطلبية وسعرها فيها، لمطابقة دفعاتها بعملة الحساب.</summary>
    internal async Task<(Guid CurrencyId, decimal Rate)> GetRateAsync(Bill order, CancellationToken ct) =>
        (await RatesAsync([order.CustomerAccountId], ct))(order.CustomerAccountId, order.CurrencyId, order.CurrencyRate, order.Date);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private IQueryable<Row> Rows() =>
        from e in entries.Query().AsNoTracking().IgnoreAutoIncludes()
        from l in e.Lines
        select new Row { Line = l, EntryId = e.Id, EntryNumber = e.Number, IsPosted = e.IsPosted, BranchId = e.BranchId, TypeId = e.JournalEntryTypeId };

    /// <summary>أسطر القيود التي يستعرضها المستخدم، على حسابات يستعرضها. المصدر: prcCheckBillPaySec.</summary>
    private async Task<IQueryable<Row>> VisibleAsync(CancellationToken ct)
    {
        var entryIds = (await access.VisibleAsync(entries.Query().IgnoreAutoIncludes(), ct)).Select(e => e.Id);
        var accountIds = (await cards.AccountsAsync(accounts.Query(), ct)).Select(a => a.Id);
        return Rows().Where(r => entryIds.Contains(r.EntryId) && accountIds.Contains(r.Line.AccountId));
    }

    /// <summary>الربط يظهر لمن يستعرض طرفيه. طرف دفعة الطلبية ليس سطر قيد، فلا يُفحص هنا.</summary>
    private async Task<IQueryable<DebtSettlement>> VisibleAsync(IQueryable<DebtSettlement> query, CancellationToken ct)
    {
        var (all, visible) = (Rows().Select(r => r.Line.Id), (await VisibleAsync(ct)).Select(r => r.Line.Id));
        return query.Where(s => (!all.Contains(s.DebtLineId) || visible.Contains(s.DebtLineId)) && (!all.Contains(s.PaymentLineId) || visible.Contains(s.PaymentLineId)));
    }

    private async Task<Bill> GetBillAsync(Guid id, CancellationToken ct)
    {
        var bill = await bills.GetRequiredAsync(id, ct);
        await access.EnsureAsync(await billTypes.GetRequiredAsync(bill.BillTypeId, ct), DocumentAccess.BrowseOf(bill), bill, ct);
        return bill;
    }

    private async Task<IQueryable<Row>> SelectAsync(Guid accountId, DateTime? from, DateTime? to, Guid? costCenterId, CancellationToken ct)
    {
        var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
        var query = (await VisibleAsync(ct)).Where(r => accountIds.Contains(r.Line.AccountId));
        if (from is { } first)
            query = query.Where(r => r.Line.Date >= first);
        if (to is { } last)
            query = query.Where(r => r.Line.Date <= last);
        if (costCenterId is not { } center || center == Guid.Empty)
            return query;
        var centers = await scope.OfCostCenterAsync(center, ct);
        return query.Where(r => centers.Contains(r.Line.CostCenterId));
    }

    /// <summary>الأسطر الأقدم أولاً، وما رُبط من كل منها، ومستندها.</summary>
    private async Task<List<Loaded>> LoadAsync(IQueryable<Row> query, CancellationToken ct)
    {
        query = query.Where(r => r.Line.Debit > 0 || r.Line.Credit > 0);
        var rows = await query.OrderBy(r => r.Line.Date).ThenBy(r => r.EntryNumber).ThenBy(r => r.Line.Number).ToListAsync(ct);
        var asDebt = await (from s in settlements.Query() join r in query on s.DebtLineId equals r.Line.Id select new { Id = s.DebtLineId, s.Value }).ToListAsync(ct);
        var asPayment = await (
            from s in settlements.Query()
            join r in query on s.PaymentLineId equals r.Line.Id
            select new { Id = s.PaymentLineId, Value = s.PayValue == 0 ? s.Value : s.PayValue }).ToListAsync(ct);
        var settled = asDebt.Concat(asPayment).GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.Sum(x => x.Value));
        var documents = (await sources.Query().AsNoTracking().Where(s => query.Any(r => r.EntryId == s.JournalEntryId)).ToListAsync(ct))
            .DistinctBy(s => s.JournalEntryId).ToDictionary(s => s.JournalEntryId);
        return rows.ConvertAll(r => new Loaded(r, settled.GetValueOrDefault(r.Line.Id), documents.GetValueOrDefault(r.EntryId)));
    }

    private static SettlementState StateOf(Loaded line) =>
        line.Settled <= Tolerance.Price ? SettlementState.Open
        : line.Amount - line.Settled <= Tolerance.Price ? SettlementState.Settled : SettlementState.Partial;

    /// <summary>المطابقة بعملة الحساب: بسعر السطر إذا كان بها، وإلا فبسعرها في تاريخه.</summary>
    private async Task<Func<Loaded, DebtLine>> DebtLinesAsync(IEnumerable<Guid> accountIds, CancellationToken ct)
    {
        var rateOf = await RatesAsync(accountIds, ct);
        return l =>
        {
            var (currencyId, rate) = rateOf(l.Line.AccountId, l.Line.CurrencyId, l.Line.CurrencyRate, l.Line.Date);
            return new DebtLine(l.Line.Id, currencyId, rate, l.Amount - l.Settled, l.BillId);
        };
    }

    private async Task<Func<Guid, Guid, decimal, DateTime, (Guid CurrencyId, decimal Rate)>> RatesAsync(IEnumerable<Guid> accountIds, CancellationToken ct)
    {
        var ids = accountIds.Distinct().ToList();
        var currencyOf = await accounts.Query().Where(a => ids.Contains(a.Id)).Select(a => new { a.Id, a.CurrencyId }).ToDictionaryAsync(a => a.Id, a => a.CurrencyId, ct);
        var cards = await currencies.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        var used = currencyOf.Values.Distinct().ToList();
        var history = await rates.Query().AsNoTracking().Where(r => used.Contains(r.CurrencyId)).ToListAsync(ct);
        return (accountId, usedCurrencyId, usedRate, date) =>
        {
            var currencyId = currencyOf[accountId];
            return (currencyId, usedCurrencyId == currencyId ? usedRate
                : cards.TryGetValue(currencyId, out var currency) ? CurrencyConverter.RateAt(currency, date, history) : 1);
        };
    }

    /// <param name="target">عملة المبالغ، أو null للأساسية.</param>
    private async Task<List<DebtLineResponse>> ToResponsesAsync(List<Loaded> lines, Currency? target, CancellationToken ct)
    {
        var accountIds = lines.Select(l => l.Line.AccountId).Distinct().ToList();
        var cards = await accounts.Query().Where(a => accountIds.Contains(a.Id)).Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, ct);
        var documentIds = lines.Select(l => l.Source?.SourceId ?? Guid.Empty).Where(id => id != Guid.Empty).Distinct().ToList();
        var due = (await terms.Query().Where(t => documentIds.Contains(t.OwnerId)).Select(t => new { Id = t.OwnerId, t.DueDate }).ToListAsync(ct))
            .Concat(await cheques.Query().Where(c => documentIds.Contains(c.Id) && c.State == ChequeState.Pending).Select(c => new { c.Id, c.DueDate }).ToListAsync(ct))
            .Where(x => x.DueDate != Entity.NoDate).GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.Min(x => x.DueDate));
        var history = target is null ? [] : await rates.Query().AsNoTracking().Where(r => r.CurrencyId == target.Id).ToListAsync(ct);
        return lines.ConvertAll(l =>
        {
            var line = l.Line;
            var card = cards.GetValueOrDefault(line.AccountId);
            var documentId = l.Source?.SourceId ?? Guid.Empty;
            return new DebtLineResponse(line.Id, l.Row.EntryId, l.Row.EntryNumber, line.Date, due.TryGetValue(documentId, out var date) ? date : null,
                line.AccountId, card?.Code ?? "", card is null ? "" : LocalName.Of(card.Name, card.LatinName), l.IsDebit, Convert(l.Amount), Convert(l.Settled),
                StateOf(l), l.Row.IsPosted, l.Source?.SourceType ?? JournalEntrySourceType.None, documentId, l.Source?.SourceNumber ?? 0, line.ContraAccountId,
                line.CostCenterId, l.Row.BranchId, line.Class, line.Notes);

            decimal Convert(decimal amount) =>
                target is null ? amount : CurrencyConverter.FromBase(amount, line.CurrencyId, line.CurrencyRate, target, line.Date, history);
        });
    }

    private async Task<List<SettlementResponse>> ToResponsesAsync(List<DebtSettlement> rows, CancellationToken ct)
    {
        var ids = rows.SelectMany(s => new[] { s.DebtLineId, s.PaymentLineId }).Distinct().ToList();
        var lines = (await ToResponsesAsync(await LoadAsync(Rows().Where(r => ids.Contains(r.Line.Id)), ct), null, ct)).ToDictionary(l => l.LineId);
        return [.. rows.Select(s => new SettlementResponse(s.Id, s.Value, s.TakenFromPayment, s.CurrencyId, s.CurrencyRate,
                s.PayCurrencyRate == 0 ? s.CurrencyRate : s.PayCurrencyRate, lines.GetValueOrDefault(s.DebtLineId), lines.GetValueOrDefault(s.PaymentLineId)))
            .OrderBy(s => s.Payment?.Date).ThenBy(s => s.Payment?.EntryNumber).ThenBy(s => s.Debt?.Date)];
    }
}
