using AlMamoun.Application.Costing;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Orders;
using AlMamoun.Application.Security;
using AlMamoun.Application.Stores;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.DTOs.Years;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Years;

/// <summary>
/// يقرأ من الملف الحالي ما يُنقل إلى السنة الجديدة، ولا يغيّر شيئاً. المصدر: prcReadAccountsList و prcPrepareFPBill
/// و prcGnerateMaturityBillEntris و prcTransAccAge و prcTransMatAge و prcCopyOrder.
/// </summary>
public sealed class YearCarryover(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Account> accounts,
    IRepository<DebtAge> ages,
    IRepository<Customer> customers,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<PaymentTerm> terms,
    IRepository<Material> materials,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<Cheque> cheques,
    IRepository<ChequeType> chequeTypes,
    IRepository<OrderInfo> orderInfos,
    IRepository<OrderRelation> orderRelations,
    IRepository<Option> options,
    IDueBillService dueBills,
    IInventoryCostService inventory,
    StockMovements stockMovements,
    StockOnHand stockOnHand,
    OrderTracker orderTracker,
    CurrencyService currencies,
    CardScope scope,
    UserAccess access)
{
    private const int OpeningGoods = 1;
    private const int ClosingGoods = 2;

    /// <summary>الأوراق التي تُنقل. المصدر: prcReTrance.</summary>
    private static readonly ChequeState[] OpenCheques =
    [
        ChequeState.Pending, ChequeState.PartiallySettled, ChequeState.UnderCollection, ChequeState.Endorsed, ChequeState.UnderDiscounting,
        ChequeState.Discounted, ChequeState.Undelivered
    ];

    private sealed record Key(Guid AccountId, Guid CostCenterId, Guid BranchId);

    internal async Task<YearSnapshot> LoadAsync(NewYearRequest request, CancellationToken ct)
    {
        // الأرصدة المنقولة كاملة مهما كانت درجات من ينقلها، وصلاحيته على العملية نفسها تُفحص قبلها
        access.Trust();
        var end = (request.PeriodEnd ?? await options.GetDateAsync(OptionNames.PeriodEnd, ct))?.Date
            ?? throw new DomainException("Required", Messages.ValueRequired, nameof(request.PeriodEnd));
        var start = end.AddDays(1);
        var newEnd = (request.NewPeriodEnd ?? start.AddYears(1).AddDays(-1)).Date;
        if (newEnd < start)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var resultId = request.ResultAccountId ?? await options.GetGuidAsync(OptionNames.ProfitAccount, ct);
        if (resultId == Guid.Empty)
            throw new DomainException("Required", Messages.ValueRequired, nameof(request.ResultAccountId));

        var cards = await accounts.Query().AsNoTracking().ToDictionaryAsync(a => a.Id, ct);
        var result = cards.GetValueOrDefault(resultId) ?? throw RepositoryExtensions.NotFound<Account>();
        result.EnsureAcceptsEntries();
        var closed = await ClosedAccountsAsync(request, cards, ct);
        if (closed.Contains(resultId))
            throw new DomainException("ClosingTarget", Messages.ClosingTargetInvalid, result, cards[result.FinalAccountId]);

        var goodsEntry = request.GoodsEntry ?? !await bills.Query().AnyAsync(b => b.IsPosted && types.Query().Any(t => t.Id == b.BillTypeId && t.ContinuousInventory), ct);
        var goodsAccounts = await GoodsAccountsAsync(ct);
        // في الجرد الدوري رصيد بضاعة أول المدة القديم من نتيجة السنة، ويحل محله تقييم الموجود الآن
        if (goodsEntry)
            closed.UnionWith(goodsAccounts.All);

        var baseCurrency = (await currencies.ResolveAsync(null, 1, start, ct)).Id;
        var (sums, profit) = await SumAsync(request.ByCostCenter, cards, closed, baseCurrency, ct);
        var totals = sums.GroupBy(s => s.Key.AccountId).ToDictionary(g => g.Key, g => g.Sum(s => s.Value.Base));
        var (dues, dueEntries) = request.CarryDues ? await DuesAsync(request.ByCostCenter, cards, closed, baseCurrency, sums, ct) : ([], []);
        var ageOf = request.CarryAges ? await AgesAsync(request.ByCostCenter, sums, dueEntries, end, ct) : [];
        var balances = sums.Where(s => Math.Abs(s.Value.Base) > Tolerance.Price || Math.Abs(s.Value.Own) > Tolerance.Price)
            .Select(s => new YearBalance(s.Key.AccountId, s.Key.CostCenterId, s.Key.BranchId, CurrencyOf(cards[s.Key.AccountId], baseCurrency),
                s.Value.Base, s.Value.Own, ageOf.GetValueOrDefault(s.Key) ?? []))
            .OrderBy(b => b.BranchId).ThenBy(b => cards[b.AccountId].Code, StringComparer.Ordinal).ToList();

        var goods = await GoodsAsync(request, end, goodsAccounts.Of, ct);
        var (openCheques, left) = await ChequesAsync(ct);
        var later = await entries.Query().CountAsync(e => e.Date >= start, ct) + await bills.Query().CountAsync(b => b.Date >= start && b.IsPosted, ct);
        return new YearSnapshot(end, start, newEnd, resultId, request.VoucherTypeId ?? await options.GetGuidAsync(OptionNames.OpeningVoucherType, ct), baseCurrency,
            goodsEntry, profit, balances, totals, dues, goods.FindAll(g => g.Quantity > 0), goods.FindAll(g => g.Quantity < 0), openCheques, left,
            request.CarryOrders ? await OrdersAsync(ct) : [], later);
    }

    // ── الحسابات ─────────────────────────────────────────────────────────────

    /// <summary>الحسابات التي تنتهي أرصدتها مع السنة: كل ما يصب في الختامية المقفلة أو في ختامي تحتها.</summary>
    private async Task<HashSet<Guid>> ClosedAccountsAsync(NewYearRequest request, Dictionary<Guid, Account> cards, CancellationToken ct)
    {
        var finals = request.ClosedFinalAccountIds ?? [.. cards.Values.Where(a => a.Statement == FinancialStatement.Income).Select(a => a.Id)];
        if (finals.Count == 0)
            throw new DomainException("YearFinals", Messages.YearFinalsRequired);
        var all = new HashSet<Guid>();
        foreach (var id in finals)
        {
            (cards.GetValueOrDefault(id) ?? throw RepositoryExtensions.NotFound<Account>()).EnsureFinal();
            all.UnionWith((await scope.OfAccountAsync(id, ct)).Select(a => a.Id).Where(i => cards[i].Type == AccountType.Final));
        }
        return [.. cards.Values.Where(a => a.Type != AccountType.Final && all.Contains(a.FinalAccountId)).Select(a => a.Id)];
    }

    private sealed class Sum
    {
        public decimal Base { get; set; }
        public decimal Own { get; set; }
    }

    private static Guid CurrencyOf(Account account, Guid baseCurrency) => account.CurrencyId == Guid.Empty ? baseCurrency : account.CurrencyId;

    /// <summary>أرصدة الحسابات المنقولة بالعملتين، وناتج الحسابات المقفلة.</summary>
    private async Task<(Dictionary<Key, Sum> Sums, decimal Profit)> SumAsync(
        bool byCostCenter, Dictionary<Guid, Account> cards, HashSet<Guid> closed, Guid baseCurrency, CancellationToken ct)
    {
        var rows = await entries.Query().Where(e => e.IsPosted)
            .SelectMany(e => e.Lines, (e, l) => new { l.AccountId, l.CostCenterId, e.BranchId, l.CurrencyId, l.CurrencyRate, l.Date, l.Debit, l.Credit })
            .GroupBy(l => new { l.AccountId, l.CostCenterId, l.BranchId, l.CurrencyId, l.CurrencyRate, l.Date })
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);
        var convert = await ConvertersAsync(rows.Select(r => r.Key.AccountId), cards, baseCurrency, ct);
        var sums = new Dictionary<Key, Sum>();
        var profit = 0m;
        foreach (var row in rows)
        {
            var net = row.Debit - row.Credit;
            if (closed.Contains(row.Key.AccountId))
            {
                profit -= net;
                continue;
            }
            var sum = SumOf(sums, new Key(row.Key.AccountId, byCostCenter ? row.Key.CostCenterId : Guid.Empty, row.Key.BranchId));
            sum.Base += net;
            sum.Own += convert[CurrencyOf(cards[row.Key.AccountId], baseCurrency)](net, row.Key.CurrencyId, row.Key.CurrencyRate, row.Key.Date);
        }
        return (sums, profit);
    }

    private static Sum SumOf(Dictionary<Key, Sum> sums, Key key) => sums.TryGetValue(key, out var sum) ? sum : sums[key] = new Sum();

    private async Task<Dictionary<Guid, Func<decimal, Guid, decimal, DateTime, decimal>>> ConvertersAsync(
        IEnumerable<Guid> accountIds, Dictionary<Guid, Account> cards, Guid baseCurrency, CancellationToken ct)
    {
        var result = new Dictionary<Guid, Func<decimal, Guid, decimal, DateTime, decimal>>();
        foreach (var id in accountIds.Distinct().Select(a => CurrencyOf(cards[a], baseCurrency)).Distinct())
            result[id] = await currencies.ConverterAsync(id == baseCurrency ? null : id, ct);
        return result;
    }

    /// <summary>الفواتير التي لم تُسدّد، ويُطرح كل منها من رصيد حسابه.</summary>
    private async Task<(List<YearDue> Dues, HashSet<Guid> Entries)> DuesAsync(
        bool byCostCenter, Dictionary<Guid, Account> cards, HashSet<Guid> closed, Guid baseCurrency, Dictionary<Key, Sum> sums, CancellationToken ct)
    {
        var rows = (await dueBills.GetListAsync(new DueBillFilter(), ct)).Where(r => r.Remaining > Tolerance.Price && !closed.Contains(r.AccountId)).ToList();
        var ids = rows.ConvertAll(r => r.Id);
        var posted = (await (
            from s in sources.Query()
            join e in entries.Query().IgnoreAutoIncludes() on s.JournalEntryId equals e.Id
            where e.IsPosted && ids.Contains(s.SourceId) && (s.SourceType == JournalEntrySourceType.Bill || s.SourceType == JournalEntrySourceType.OpeningDue)
            select new { s.SourceId, e.Id }).ToListAsync(ct)).ToLookup(e => e.SourceId, e => e.Id);
        var termOf = (await terms.Query().AsNoTracking().Where(t => t.OwnerType == PaymentTermOwner.Bill && ids.Contains(t.OwnerId)).ToListAsync(ct))
            .DistinctBy(t => t.OwnerId).ToDictionary(t => t.OwnerId);
        var convert = await ConvertersAsync(rows.Select(r => r.AccountId), cards, baseCurrency, ct);

        var dues = new List<YearDue>();
        foreach (var row in rows.Where(r => posted.Contains(r.Id)))
        {
            var term = termOf[row.Id];
            var rate = term.CurrencyRate == 0 ? 1 : term.CurrencyRate;
            var signed = row.IsReceivable ? row.Remaining : -row.Remaining;
            var centerId = byCostCenter ? row.CostCenterId : Guid.Empty;
            var sum = SumOf(sums, new Key(row.AccountId, centerId, row.BranchId));
            sum.Base -= signed;
            sum.Own -= convert[CurrencyOf(cards[row.AccountId], baseCurrency)](signed, term.CurrencyId, rate, row.Date);
            dues.Add(new YearDue(row.Id, row.AccountId, centerId, row.BranchId, row.BillTypeId, row.IsReceivable, row.Remaining / rate, row.Remaining, term.CurrencyId, rate,
                row.DueDate, row.Date, row.IsOpening ? row.Notes : $"{row.BillTypeName}: {row.Number}: {row.Date:yyyy-MM-dd}"));
        }
        return (dues, [.. posted.SelectMany(e => e)]);
    }

    /// <summary>تواريخ ما بقي من ديون الزبائن بعد إخراج الاستحقاقات: الأحدث لم يُسدّد بعد.</summary>
    private async Task<Dictionary<Key, IReadOnlyList<YearAge>>> AgesAsync(
        bool byCostCenter, Dictionary<Key, Sum> sums, HashSet<Guid> dueEntries, DateTime end, CancellationToken ct)
    {
        var owners = customers.Query().Where(c => c.AccountId != Guid.Empty).Select(c => c.AccountId);
        var lines = (await entries.Query().Where(e => e.IsPosted)
            .SelectMany(e => e.Lines, (e, l) => new { EntryId = e.Id, e.Number, e.BranchId, l.Id, l.AccountId, l.CostCenterId, l.Date, l.Debit, l.Credit, l.CurrencyId, l.CurrencyRate })
            .Where(l => owners.Contains(l.AccountId)).ToListAsync(ct)).FindAll(l => !dueEntries.Contains(l.EntryId));
        var old = (await ages.Query().AsNoTracking().Where(a => a.Type == DebtAgeType.EntryLine).ToListAsync(ct)).ToLookup(a => a.ReferenceId);
        var result = new Dictionary<Key, IReadOnlyList<YearAge>>();
        foreach (var group in lines.GroupBy(l => new Key(l.AccountId, byCostCenter ? l.CostCenterId : Guid.Empty, l.BranchId)))
        {
            if (!sums.TryGetValue(group.Key, out var sum) || Math.Abs(sum.Base) <= Tolerance.Price)
                continue;
            var parts = group.Where(l => sum.Base > 0 ? l.Debit > 0 : l.Credit > 0).OrderByDescending(l => l.Date).ThenByDescending(l => l.Number)
                .SelectMany(l => old.Contains(l.Id)
                    ? old[l.Id].Select(a => new YearAge(a.Date, a.Value, a.CurrencyId, a.CurrencyRate))
                    : [new YearAge(l.Date, l.Debit + l.Credit, l.CurrencyId, l.CurrencyRate)]);
            var (taken, rest) = DebtAging.Newest(parts.OrderByDescending(p => p.Date), p => p.Value, Math.Abs(sum.Base));
            result[group.Key] = [.. taken.Select(t => t.Source with { Value = t.Taken }), .. rest > 0 ? new[] { new YearAge(end, rest) } : []];
        }
        return result;
    }

    // ── البضاعة ──────────────────────────────────────────────────────────────

    /// <summary>حساب بضاعة أول المدة لكل مادة، وكل حسابات بضاعة أول المدة وآخرها.</summary>
    private async Task<(Func<Guid, Guid> Of, HashSet<Guid> All)> GoodsAccountsAsync(CancellationToken ct)
    {
        var system = await types.Query().AsNoTracking().Where(t => t.Group == BillTypeGroup.System && (t.SortNumber == OpeningGoods || t.SortNumber == ClosingGoods)).ToListAsync(ct);
        var typeIds = system.ConvertAll(t => t.Id);
        var special = await materialAccounts.Query().AsNoTracking().Where(a => a.Type != MaterialAccountsOwner.Computed && typeIds.Contains(a.BillTypeId) && a.MaterialAccountId != Guid.Empty).ToListAsync(ct);
        var opening = system.Find(t => t.SortNumber == OpeningGoods);
        var ofMaterial = special.Where(a => a.BillTypeId == opening?.Id).DistinctBy(a => a.ObjectId).ToDictionary(a => a.ObjectId, a => a.MaterialAccountId);
        return (id => ofMaterial.GetValueOrDefault(id, opening?.DefaultBillAccountId ?? Guid.Empty),
            [.. system.Select(t => t.DefaultBillAccountId).Concat(special.Select(a => a.MaterialAccountId)).Where(id => id != Guid.Empty)]);
    }

    private async Task<List<YearGoods>> GoodsAsync(NewYearRequest request, DateTime end, Func<Guid, Guid> accountOf, CancellationToken ct)
    {
        var cards = await materials.Query().AsNoTracking().Where(m => m.Type != MaterialType.Service).ToDictionaryAsync(m => m.Id, ct);
        var movements = await stockMovements.LoadAsync(cards, null, end, ct);
        var prices = (await inventory.GetValuationAsync(new InventoryValuationFilter
            { To = end, Method = request.GoodsPrice, ByStore = true, CostPerStore = request.CostPerStore, IncludeEmpty = true }, ct))
            .Rows.ToDictionary(r => (r.MaterialId, r.StoreId!.Value), r => r.Price);
        var returns = (await types.Query().Where(t => t.Kind == BillKind.SaleReturn).Select(t => t.Id).ToListAsync(ct)).ToHashSet();
        var old = request.CarryAges ? (await ages.Query().AsNoTracking().Where(a => a.Type == DebtAgeType.BillItem).ToListAsync(ct)).ToLookup(a => a.ReferenceId) : null;

        var serials = new Dictionary<Guid, List<StockOnHand.Row>>();
        var withSerials = materials.Query().Where(m => m.HasSerialNumbers);
        foreach (var storeId in movements.SelectMany(g => g).Where(m => cards[m.MaterialId].HasSerialNumbers).Select(m => m.StoreId).Distinct())
            serials[storeId] = (await stockOnHand.GetAsync(storeId, end, withSerials, ct)).FindAll(r => r.Serial.Length > 0);

        var result = new List<YearGoods>();
        foreach (var material in movements.OrderBy(g => cards[g.Key].Code, StringComparer.Ordinal))
        {
            var card = cards[material.Key];
            foreach (var branch in material.GroupBy(m => m.BranchId))
            {
                var pool = old is null ? null : branch.Where(m => m.IsInput && !m.IsTransfer && !returns.Contains(m.BillTypeId)).OrderByDescending(m => m.Date).ThenByDescending(m => m.BillNumber)
                    .SelectMany(m => old.Contains(m.ItemId) ? old[m.ItemId].Select(a => new YearAge(a.Date, a.Value)) : [new YearAge(m.Date, m.Moved)])
                    .OrderByDescending(a => a.Date).ToList();
                foreach (var store in branch.GroupBy(m => m.StoreId))
                {
                    var total = store.Sum(m => m.Direction * m.Moved);
                    var batches = card.HasExpireDate
                        ? ExpiryStock.Allocate(store).Batches.GroupBy(b => (b.ExpireDate, IsMissing: b.Remaining < 0)).Select(b => (b.Key.ExpireDate, Quantity: b.Sum(x => x.Remaining))).ToList()
                        : [(ExpireDate: Entity.NoDate, Quantity: total)];
                    foreach (var (expireDate, quantity) in batches.Where(b => Math.Abs(b.Quantity) > Tolerance.Quantity))
                    {
                        var share = total == 0 ? 0 : quantity / total;
                        var own = quantity <= 0 ? [] : TakeSerials(store.Key, card.Id, expireDate, quantity);
                        result.Add(new YearGoods(card.Id, store.Key, branch.Key, expireDate, quantity,
                            card.HasVariableFactor(MaterialUnit.Second) ? store.Sum(m => m.Direction * m.Quantity2) * share : 0,
                            card.HasVariableFactor(MaterialUnit.Third) ? store.Sum(m => m.Direction * m.Quantity3) * share : 0,
                            prices.GetValueOrDefault((card.Id, store.Key)), accountOf(card.Id), own, quantity > 0 ? TakeAges(pool, quantity) : []));
                    }
                }
            }
        }
        return result;

        IReadOnlyList<string> TakeSerials(Guid storeId, Guid materialId, DateTime expireDate, decimal quantity)
        {
            if (!serials.TryGetValue(storeId, out var rows))
                return [];
            var taken = rows.Where(r => r.MaterialId == materialId && r.ExpireDate == expireDate).Take((int)quantity).ToList();
            rows.RemoveAll(taken.Contains);
            return [.. taken.Select(r => r.Serial)];
        }

        // ما أُخذ لمستودع لا يؤخذ لآخر
        static IReadOnlyList<YearAge> TakeAges(List<YearAge>? pool, decimal quantity)
        {
            if (pool is null)
                return [];
            var (parts, _) = DebtAging.Newest(pool, a => a.Value, quantity);
            pool.RemoveRange(0, parts.Count);
            if (parts is [.., var last] && last.Source.Value - last.Taken > Tolerance.Quantity)
                pool.Insert(0, last.Source with { Value = last.Source.Value - last.Taken });
            return parts.ConvertAll(p => p.Source with { Value = p.Taken });
        }
    }

    // ── الأوراق والطلبيات ────────────────────────────────────────────────────

    private async Task<(List<Guid> Carried, int Left)> ChequesAsync(CancellationToken ct)
    {
        var open = await (
            from c in cheques.Query().IgnoreAutoIncludes()
            join t in chequeTypes.Query() on c.ChequeTypeId equals t.Id
            where OpenCheques.Contains(c.State)
            select new { c.Id, c.State, c.Value, c.CollectedValue, t.IsTransfer }).ToListAsync(ct);
        // المقبوضة على دفعات غطّت كل قيمتها تبقى بحالة "جزئياً"، وهي منتهية
        var live = open.FindAll(c => c.State != ChequeState.PartiallySettled || c.Value - c.CollectedValue > Tolerance.Price);
        return ([.. live.Where(c => c.IsTransfer).Select(c => c.Id)], live.Count(c => !c.IsTransfer));
    }

    /// <summary>الطلبيات المفتوحة التي لم تصل كل كمياتها، ومعها ما اكتمل مما قُسّم منها.</summary>
    private async Task<List<Guid>> OrdersAsync(CancellationToken ct)
    {
        var active = orderInfos.Query().Where(i => i.Finished == 0 && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
        var loaded = await bills.Query().AsNoTracking().Where(b => active.Contains(b.Id)).ToListAsync(ct);
        var open = (await orderTracker.LoadAsync(loaded, ct)).Where(t => !t.Progress.IsComplete).Select(t => t.Order.Id).ToHashSet();
        var children = await orderRelations.Query().Where(r => open.Contains(r.ParentOrderId)).Select(r => r.OrderId).ToListAsync(ct);
        return [.. open.Union(children)];
    }
}
