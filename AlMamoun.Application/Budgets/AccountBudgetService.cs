using AlMamoun.Contracts.DTOs.Budgets;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;

namespace AlMamoun.Application.Budgets;

/// <summary>الموازنات التقديرية.</summary>
public sealed class AccountBudgetService(
    IRepository<AccountBudget> budgets,
    IRepository<BudgetPeriod> periods,
    IRepository<CostCenterBudgetOrder> centerOrder,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<Branch> branchCards,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    BudgetGuard guard,
    CardScope scope,
    BranchAccess branches,
    IUnitOfWork unitOfWork) : IAccountBudgetService
{
    // ── البطاقة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AccountBudgetSummary>> GetListAsync(
        Guid? accountId = null, Guid? costCenterId = null, Guid? periodId = null, CancellationToken ct = default)
    {
        var query = budgets.Query().AsNoTracking()
            .Where(b => (costCenterId == null && periodId == null) || b.Lines.Any(l =>
                (costCenterId == null || l.CostCenterId == costCenterId) && (periodId == null || l.PeriodId == periodId)));
        if (accountId is { } id)
        {
            var ids = (await scope.OfAccountAsync(id, ct)).ConvertAll(a => a.Id);
            query = query.Where(b => ids.Contains(b.AccountId));
        }
        var rows = await (
            from b in query
            join a in accounts.Query() on b.AccountId equals a.Id
            orderby a.Code
            select new { b.Id, b.Number, b.AccountId, a.Code, a.Name, a.LatinName, Debit = b.Lines.Sum(l => l.Debit), Credit = b.Lines.Sum(l => l.Credit), b.Lines.Count })
            .ToListAsync(ct);
        return [.. rows.Select(b => new AccountBudgetSummary(b.Id, b.Number, b.AccountId, b.Code, LocalName.Of(b.Name, b.LatinName), b.Debit, b.Credit, b.Count))];
    }

    // المصدر: GetBugetCard
    public async Task<AccountBudgetDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var budget = await budgets.GetRequiredAsync(id, ct);
        var account = await accounts.GetRequiredAsync(budget.AccountId, ct);
        var responseOf = await LineResponsesAsync(budget.Lines, ct);
        return new AccountBudgetDetails(budget.Id, budget.Number, account.Id, account.Code, LocalName.Of(account.Name, account.LatinName),
            budget.Security, [.. budget.Lines.OrderBy(l => l.Number).Select(responseOf)]);
    }

    public Task<Guid> CreateAsync(AccountBudgetRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var account = await accounts.GetRequiredAsync(request.AccountId ?? Guid.Empty, ct);
            if (await budgets.Query().AnyAsync(b => b.AccountId == account.Id, ct))
                throw new DomainException("BudgetExists", Messages.BudgetExists, account);
            var budget = new AccountBudget(account, await budgets.Query().NextNumberAsync(b => b.Number, ct));
            await ApplyAsync(budget, request, ct);
            await budgets.AddAsync(budget, ct);
            return budget.Id;
        }, ct);

    public Task UpdateAsync(Guid id, AccountBudgetRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await budgets.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            budgets.Remove(await budgets.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(AccountBudget budget, AccountBudgetRequest request, CancellationToken ct)
    {
        budget.ChangeSecurity(request.Security ?? budget.Security);
        if (request.Lines is not { } lines)
            return;
        foreach (var center in (await costCenters.LoadRequiredAsync(Sent(l => l.CostCenterId), ct)).Values)
            center.EnsureCanHaveBudget();
        await periods.LoadRequiredAsync(Sent(l => l.PeriodId), ct);
        foreach (var branchId in Sent(l => l.BranchId).Distinct())
            await branches.EnsureUsableAsync(branchId, ct);
        budget.SetLines([.. lines.Select(l => new AccountBudgetLine(l.CostCenterId ?? Guid.Empty, l.PeriodId ?? Guid.Empty, l.BranchId ?? Guid.Empty, l.Debit, l.Credit))]);

        IEnumerable<Guid> Sent(Func<AccountBudgetLineRequest, Guid?> card) => lines.Select(card).OfType<Guid>().Where(id => id != Guid.Empty);
    }

    // المصدر: PrcImportBudgetCard. الأصل يترك السطر الذي رمز حسابه خطأ دون تنبيه، ويجعل الذي رمز مركزه خطأ بلا مركز
    public Task<IReadOnlyList<BudgetImportResult>> ImportAsync(BudgetImportRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync<IReadOnlyList<BudgetImportResult>>(async () =>
        {
            var accountOf = await FindByCodeAsync(accounts, request.Rows.Select(r => r.AccountCode), ct);
            var centerOf = await FindByCodeAsync(costCenters, request.Rows.Select(r => r.CostCenterCode), ct);
            var periodOf = await FindByCodeAsync(periods, request.Rows.Select(r => r.PeriodCode), ct);
            var allBranches = await branchCards.Query().AsNoTracking().ToListAsync(ct);
            var branchOf = allBranches.ToLookup(b => b.Code, StringComparer.OrdinalIgnoreCase);
            var accountIds = accountOf.SelectMany(a => a).Select(a => a.Id).ToList();
            var budgetOf = (await budgets.Query().Where(b => accountIds.Contains(b.AccountId)).ToListAsync(ct))
                .DistinctBy(b => b.AccountId).ToDictionary(b => b.AccountId);
            var next = await budgets.Query().NextNumberAsync(b => b.Number, ct);

            var results = new List<BudgetImportResult>();
            foreach (var row in request.Rows)
                results.Add(new BudgetImportResult(results.Count + 1, await ImportAsync(row)));
            return results;

            async Task<BudgetImportStatus> ImportAsync(BudgetImportRow row)
            {
                if (accountOf[row.AccountCode].FirstOrDefault() is not { } account)
                    return BudgetImportStatus.UnknownAccount;
                CostCenter? center = null;
                if (!string.IsNullOrEmpty(row.CostCenterCode) && (center = centerOf[row.CostCenterCode].FirstOrDefault()) is null)
                    return BudgetImportStatus.UnknownCostCenter;
                BudgetPeriod? period = null;
                if (!string.IsNullOrEmpty(row.PeriodCode) && (period = periodOf[row.PeriodCode].FirstOrDefault()) is null)
                    return BudgetImportStatus.UnknownPeriod;
                Branch? branch = null;
                if (!string.IsNullOrEmpty(row.BranchCode) && (branch = branchOf[row.BranchCode].FirstOrDefault()) is null)
                    return BudgetImportStatus.UnknownBranch;
                if (!AccountBudget.CanHaveBudget(account) || center is { HasItems: true } || branch?.IsMainIn(allBranches) == true)
                    return BudgetImportStatus.CardNotAllowed;
                if (!AccountBudgetLine.AreValid(row.Debit, row.Credit))
                    return BudgetImportStatus.InvalidAmount;

                if (!budgetOf.TryGetValue(account.Id, out var budget))
                {
                    budgetOf[account.Id] = budget = new AccountBudget(account, next++);
                    await budgets.AddAsync(budget, ct);
                }
                var (centerId, periodId, branchId) = (center?.Id ?? Guid.Empty, period?.Id ?? Guid.Empty, branch?.Id ?? Guid.Empty);
                if (budget.FindLine(centerId, periodId, branchId) is not { } line)
                {
                    budget.AddLine(new AccountBudgetLine(centerId, periodId, branchId, row.Debit, row.Credit));
                    return BudgetImportStatus.Added;
                }
                if (!request.UpdateExisting)
                    return BudgetImportStatus.AlreadyExists;
                line.SetAmounts(row.Debit, row.Credit);
                return BudgetImportStatus.Updated;
            }
        }, ct);

    private static async Task<ILookup<string, TCard>> FindByCodeAsync<TCard>(IRepository<TCard> cards, IEnumerable<string?> codes, CancellationToken ct)
        where TCard : CardEntity
    {
        var wanted = codes.OfType<string>().Where(c => c.Length > 0).Distinct().ToList();
        return (await cards.Query().AsNoTracking().Where(c => wanted.Contains(c.Code)).ToListAsync(ct)).ToLookup(c => c.Code, StringComparer.OrdinalIgnoreCase);
    }

    // ── فحص التجاوز ──────────────────────────────────────────────────────────

    // المصدر: prcCheckAccountBudgetExceed
    public async Task<BudgetCheckResponse> CheckAsync(BudgetCheckRequest request, CancellationToken ct = default)
    {
        var account = await accounts.GetRequiredAsync(request.AccountId, ct);
        if (request.CostCenterId is { } centerId && centerId != Guid.Empty)
            await costCenters.GetRequiredAsync(centerId, ct);
        var change = new BudgetGuard.Movement(account.Id, request.CostCenterId ?? Guid.Empty, request.BranchId ?? Guid.Empty,
            request.Date ?? DateTime.Today, request.Debit - request.Credit);
        var recorded = new BudgetGuard.Recorded(request.IncludePending);
        return await ToResponseAsync([change], recorded, await CheckLimitAsync(account, change.Net, recorded, ct), ct);
    }

    // المصدر: prcGetBudgetbyBill و prcGetBudgetbyOrder
    public async Task<BudgetCheckResponse> CheckBillAsync(Guid billId, bool includePending = false, CancellationToken ct = default)
    {
        var bill = await bills.GetRequiredAsync(billId, ct);
        var entryIds = await sources.Query().Where(s => s.SourceId == billId).Select(s => s.JournalEntryId).ToListAsync(ct);
        if (entryIds.Count > 0)
            return await CheckEntriesAsync(entryIds, includePending, ct);

        var changes = BudgetGuard.MovementsOf(bill, await billTypes.GetRequiredAsync(bill.BillTypeId, ct));
        var recorded = new BudgetGuard.Recorded(includePending, ExceptBill: billId);
        var limit = changes is [var change] && await accounts.GetByIdAsync(change.AccountId, ct) is { } account
            ? await CheckLimitAsync(account, change.Net, recorded, ct)
            : null;
        return await ToResponseAsync(changes, recorded, limit, ct);
    }

    // المصدر: prcCheckBudjet
    public async Task<BudgetCheckResponse> CheckEntryAsync(Guid entryId, bool includePending = false, CancellationToken ct = default)
    {
        await entries.GetRequiredAsync(entryId, ct);
        return await CheckEntriesAsync([entryId], includePending, ct);
    }

    private async Task<BudgetCheckResponse> CheckEntriesAsync(List<Guid> ids, bool includePending, CancellationToken ct)
    {
        var found = await entries.Query().AsNoTracking().Where(e => ids.Contains(e.Id)).ToListAsync(ct);
        return await ToResponseAsync([.. found.SelectMany(BudgetGuard.MovementsOf)], new BudgetGuard.Recorded(includePending, ExceptEntries: ids), null, ct);
    }

    /// <summary>سقف الرصيد في بطاقة الحساب، ومعه ما لم يُرحّل إذا طُلب ذلك.</summary>
    private async Task<DomainWarning?> CheckLimitAsync(Account account, decimal net, BudgetGuard.Recorded recorded, CancellationToken ct)
    {
        if (account.BalanceLimitSide == BalanceLimitSide.None)
            return null;
        if (recorded.IncludePending)
            net += (await guard.LoadAsync((await scope.OfAccountAsync(account.Id, ct)).ConvertAll(a => a.Id), recorded, ct)).Sum(m => m.Net) - account.Balance;
        return account.CheckLimit(net, 0);
    }

    private async Task<BudgetCheckResponse> ToResponseAsync(
        IReadOnlyList<BudgetGuard.Movement> changes, BudgetGuard.Recorded recorded, DomainWarning? limit, CancellationToken ct)
    {
        var statuses = await guard.EvaluateAsync(changes, recorded, ct);
        var accountOf = await accounts.LoadRequiredAsync(statuses.Select(s => s.Budget.AccountId), ct);
        var responseOf = await LineResponsesAsync([.. statuses.Select(s => s.Line)], ct);
        return new BudgetCheckResponse([.. statuses.Select(s =>
        {
            var account = accountOf[s.Budget.AccountId];
            return new BudgetStatusResponse(s.Budget.Id, account.Id, account.Code, LocalName.Of(account.Name, account.LatinName), responseOf(s.Line),
                s.Line.Amount, s.Actual, s.Change, s.ExceededBy);
        })], limit);
    }

    private async Task<Func<AccountBudgetLine, AccountBudgetLineResponse>> LineResponsesAsync(IReadOnlyList<AccountBudgetLine> lines, CancellationToken ct)
    {
        var centers = await NamesAsync(costCenters, lines.Select(l => l.CostCenterId), ct);
        var periodNames = await NamesAsync(periods, lines.Select(l => l.PeriodId), ct);
        var branchNames = await NamesAsync(branchCards, lines.Select(l => l.BranchId), ct);
        return l => new AccountBudgetLineResponse(l.Id, l.CostCenterId, centers.GetValueOrDefault(l.CostCenterId, ""), l.PeriodId,
            periodNames.GetValueOrDefault(l.PeriodId, ""), l.BranchId, branchNames.GetValueOrDefault(l.BranchId, ""), l.Debit, l.Credit);
    }

    private static async Task<Dictionary<Guid, string>> NamesAsync<TCard>(IRepository<TCard> cards, IEnumerable<Guid> ids, CancellationToken ct)
        where TCard : CardEntity
    {
        var wanted = ids.Where(id => id != Guid.Empty).Distinct().ToList();
        return wanted.Count == 0
            ? []
            : await cards.Query().Where(c => wanted.Contains(c.Id)).Select(c => new { c.Id, c.Name, c.LatinName })
                .ToDictionaryAsync(c => c.Id, c => LocalName.Of(c.Name, c.LatinName), ct);
    }

    // ── ترتيب مراكز الكلفة ───────────────────────────────────────────────────

    public async Task<IReadOnlyList<BudgetCostCenter>> GetCostCenterOrderAsync(CancellationToken ct = default)
    {
        var rows = await (
            from o in centerOrder.Query()
            join c in costCenters.Query() on o.CostCenterId equals c.Id
            orderby o.Number
            select new { c.Id, c.Code, c.Name, c.LatinName }).ToListAsync(ct);
        return [.. rows.Select(c => new BudgetCostCenter(c.Id, c.Code, LocalName.Of(c.Name, c.LatinName)))];
    }

    public Task SetCostCenterOrderAsync(IReadOnlyList<Guid> costCenterIds, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await costCenters.LoadRequiredAsync(costCenterIds, ct);
            var wanted = costCenterIds.Distinct().Select((id, index) => (Id: id, Number: index + 1)).ToHashSet();
            var current = await centerOrder.Query().ToListAsync(ct);
            // المركز ورقمه هما مفتاح السجل، فالذي تغيّر رقمه سجل جديد
            centerOrder.RemoveRange(current.Where(o => !wanted.Contains((o.CostCenterId, o.Number))));
            wanted.ExceptWith(current.Select(o => (o.CostCenterId, o.Number)));
            await centerOrder.AddRangeAsync(wanted.Select(w => new CostCenterBudgetOrder(w.Id, w.Number)), ct);
            return true;
        }, ct);
}
