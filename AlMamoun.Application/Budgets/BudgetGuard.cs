using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Budgets;

/// <summary>
/// يقارن الحركات بالموازنات. موازنة الحساب تشمل ما تحته، وموازنة المركز كذلك.
/// المصدر: trg_ce000_post و prcCheckBudjet و prcCheckAccountBudgetExceed و prcGetBudgetbyBill.
/// </summary>
public sealed class BudgetGuard(
    IRepository<AccountBudget> budgets,
    IRepository<BudgetPeriod> periods,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Option> options)
{
    /// <param name="Net">موجب للمدين وسالب للدائن.</param>
    internal sealed record Movement(Guid AccountId, Guid CostCenterId, Guid BranchId, DateTime Date, decimal Net);

    /// <param name="Actual">ما سُجّل دون الحركة المفحوصة.</param>
    internal sealed record Status(AccountBudget Budget, AccountBudgetLine Line, BudgetPeriod? Period, decimal Actual, decimal Change)
    {
        public decimal ExceededBy => Line.OverBy(Actual + Change);
    }

    /// <summary>الحركات التي تُقارن بها الموازنة.</summary>
    /// <param name="IncludePending">القيود غير المرحّلة، والفواتير الآجلة التي لم يولَّد قيدها.</param>
    /// <param name="ExceptEntries">القيود المفحوصة نفسها.</param>
    /// <param name="Changed">قيود رُحّلت أو فُك ترحيلها في العملية الجارية، فحالها في القاعدة قديمة.</param>
    internal sealed record Recorded(
        bool IncludePending = false, IReadOnlyCollection<Guid>? ExceptEntries = null, Guid ExceptBill = default, IReadOnlyCollection<JournalEntry>? Changed = null);

    private readonly Dictionary<Guid, JournalEntry> _changed = [];

    /// <summary>يستدعيها Ledger عند كل ترحيل أو فك ترحيل، لأن العملية قد لا تكون حُفظت بعد.</summary>
    internal void Track(JournalEntry entry) => _changed[entry.Id] = entry;

    /// <summary>الموازنات التي تجاوزها قيد رُحّل الآن، إذا كان الفحص مفعّلاً.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> CheckPostedAsync(JournalEntry entry, CancellationToken ct) =>
        await options.IsOnAsync(OptionNames.BudgetsAreChecked, ct)
            ? await ToWarningsAsync(await EvaluateAsync([.. MovementsOf(entry)], new Recorded(ExceptEntries: [entry.Id], Changed: _changed.Values), ct), ct)
            : [];

    /// <summary>الموازنات التي ستتجاوزها طلبية عندما تصير فاتورة، إذا كان الفحص مفعّلاً. المصدر: prcGetBudgetbyOrder.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> CheckOrderAsync(Bill order, BillType type, CancellationToken ct) =>
        await options.IsOnAsync(OptionNames.BudgetsAreChecked, ct)
            ? await ToWarningsAsync(await EvaluateAsync(MovementsOf(order, type), new Recorded(), ct), ct)
            : [];

    internal static IEnumerable<Movement> MovementsOf(JournalEntry entry) =>
        entry.Lines.Select(l => new Movement(l.AccountId, l.CostCenterId, entry.BranchId, l.Date, l.Debit - l.Credit));

    /// <summary>ما تضعه الفاتورة الآجلة على حساب زبونها. النقدية لا تغيّر رصيده.</summary>
    internal static IReadOnlyList<Movement> MovementsOf(Bill bill, BillType type) =>
        bill.PaymentMethod == PaymentMethod.Cash || bill.CustomerAccountId == Guid.Empty
            ? []
            : [new Movement(bill.CustomerAccountId, bill.CostCenterId, bill.BranchId, bill.Date, -type.Direction * (bill.NetTotal - bill.FirstPayment))];

    /// <summary>كل موازنة تدخل فيها حركة من الحركات المفحوصة، وما سُجّل عليها.</summary>
    internal async Task<IReadOnlyList<Status>> EvaluateAsync(IReadOnlyList<Movement> changes, Recorded recorded, CancellationToken ct)
    {
        if (changes.Count == 0 || !await budgets.Query().AnyAsync(ct))
            return [];

        var accountTree = new Tree(await accounts.Query().Select(a => new CardParent(a.Id, a.ParentId)).ToListAsync(ct));
        var centerTree = new Tree(await costCenters.Query().Select(c => new CardParent(c.Id, c.ParentId)).ToListAsync(ct));
        var touched = changes.SelectMany(c => accountTree.WithParents(c.AccountId)).Distinct().ToList();
        var found = await budgets.Query().AsNoTracking().Where(b => touched.Contains(b.AccountId)).ToListAsync(ct);
        var periodIds = found.SelectMany(b => b.Lines).Select(l => l.PeriodId).Distinct().ToList();
        var periodOf = await periods.Query().AsNoTracking().Where(p => periodIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        var concerned = found.SelectMany(b => b.Lines.Select(l => (Budget: b, Line: l)))
            .Where(x => changes.Any(c => IsIn(c, x.Budget, x.Line))).ToList();
        if (concerned.Count == 0)
            return [];
        var budgeted = concerned.Select(x => x.Budget.AccountId).ToHashSet();
        var movements = await LoadAsync(accountTree.Below(budgeted), recorded, ct);
        return [.. concerned.OrderBy(x => x.Budget.Number).ThenBy(x => x.Line.Number).Select(x => new Status(x.Budget, x.Line,
            periodOf.GetValueOrDefault(x.Line.PeriodId),
            movements.Where(m => IsIn(m, x.Budget, x.Line)).Sum(m => m.Net), changes.Where(c => IsIn(c, x.Budget, x.Line)).Sum(c => c.Net)))];

        bool IsIn(Movement m, AccountBudget budget, AccountBudgetLine line) =>
            accountTree.WithParents(m.AccountId).Contains(budget.AccountId)
            && (line.CostCenterId == m.CostCenterId || centerTree.WithParents(m.CostCenterId).Contains(line.CostCenterId))
            && (line.BranchId == Guid.Empty || line.BranchId == m.BranchId)
            && (periodOf.GetValueOrDefault(line.PeriodId)?.Contains(m.Date) ?? true);
    }

    /// <summary>الحركات المسجّلة على حسابات، مجموعة حسب المركز والفرع واليوم.</summary>
    internal async Task<List<Movement>> LoadAsync(IReadOnlyCollection<Guid> accountIds, Recorded recorded, CancellationToken ct)
    {
        var (pending, exceptBill, changed) = (recorded.IncludePending, recorded.ExceptBill, recorded.Changed ?? []);
        var checkedNow = recorded.ExceptEntries ?? [];
        var except = checkedNow.Concat(changed.Select(e => e.Id)).Distinct().ToList();
        var sums = await entries.Query().Where(e => (pending || e.IsPosted) && !except.Contains(e.Id))
            .SelectMany(e => e.Lines, (e, l) => new { l.AccountId, l.CostCenterId, e.BranchId, l.Date, l.Debit, l.Credit })
            .Where(l => accountIds.Contains(l.AccountId))
            .GroupBy(l => new { l.AccountId, l.CostCenterId, l.BranchId, l.Date })
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);
        var result = sums.ConvertAll(s => new Movement(s.Key.AccountId, s.Key.CostCenterId, s.Key.BranchId, s.Key.Date, s.Debit - s.Credit));
        result.AddRange(changed.Where(e => (pending || e.IsPosted) && !checkedNow.Contains(e.Id)).SelectMany(MovementsOf).Where(m => accountIds.Contains(m.AccountId)));
        if (!pending)
            return result;

        var withoutEntry = await bills.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(b => b.Id != exceptBill && b.PaymentMethod != PaymentMethod.Cash && accountIds.Contains(b.CustomerAccountId)
                && billTypes.Query().Any(t => t.Id == b.BillTypeId && !t.NoEntry) && !sources.Query().Any(s => s.SourceId == b.Id)).ToListAsync(ct);
        var typeOf = await billTypes.LoadRequiredAsync(withoutEntry.Select(b => b.BillTypeId), ct);
        result.AddRange(withoutEntry.SelectMany(b => MovementsOf(b, typeOf[b.BillTypeId])));
        return result;
    }

    private async Task<IReadOnlyList<DomainWarning>> ToWarningsAsync(IReadOnlyList<Status> statuses, CancellationToken ct)
    {
        var exceeded = statuses.Where(s => s.ExceededBy > 0 && s.Line.IsConsumedBy(s.Change)).ToList();
        if (exceeded.Count == 0)
            return [];
        var accountOf = await accounts.LoadRequiredAsync(exceeded.Select(s => s.Budget.AccountId), ct);
        var centerIds = exceeded.Select(s => s.Line.CostCenterId).Distinct().ToList();
        var centerOf = await costCenters.Query().Where(c => centerIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, ct);
        return [.. exceeded.Select(s => new DomainWarning("MamW00300", s.Budget.AccountId, Messages.BudgetExceeded,
            string.Join(" / ", new CardEntity?[] { accountOf[s.Budget.AccountId], centerOf.GetValueOrDefault(s.Line.CostCenterId), s.Period }.OfType<CardEntity>()),
            s.ExceededBy))];
    }

    /// <summary>شجرة بطاقات تُسأل كثيراً عما فوق البطاقة نفسها.</summary>
    private sealed class Tree(List<CardParent> cards)
    {
        private readonly Dictionary<Guid, Guid> _parentOf = cards.ToDictionary(c => c.Id, c => c.ParentId);
        private readonly Dictionary<Guid, HashSet<Guid>> _withParents = [];

        public HashSet<Guid> WithParents(Guid id) =>
            _withParents.TryGetValue(id, out var known) ? known
                : _withParents[id] = Hierarchy.WithParents(id, i => _parentOf.TryGetValue(i, out var parentId) ? parentId : null);

        public List<Guid> Below(HashSet<Guid> roots) => [.. _parentOf.Keys.Where(id => WithParents(id).Overlaps(roots))];
    }
}
