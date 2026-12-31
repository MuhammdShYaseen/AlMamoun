using AlMamoun.Application.Currencies;
using AlMamoun.Application.Orders;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// تقارير الطلبيات. المصدر: prcOrderDailyMove و prcOrdersPostedRep و PrcFillRateOrder و prcReadyOrdersRep، و prcCustOrderBalReport، و prcSPOrdersReport و prcOrderMove
/// و repPurchaseOrder، و prcLeadTime، و prcOrderDocsReport و repOrderDocuments، و repApprovalsMove و repApprovalsMoveByDate، و repOrderPayments و repOrdersCashFlow،
/// و repOrderBillsMove.
/// </summary>
public sealed class OrderReportService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Material> materials,
    IRepository<StoreBalance> balances,
    IRepository<OrderDocument> documents,
    IRepository<OrderTypeDocument> typeDocuments,
    IRepository<OrderDocumentAchievement> achievements,
    IRepository<User> users,
    IRepository<Option> options,
    OrderLines orderLines,
    DocumentAccess access,
    StockAccess stock,
    OrderTracker tracker,
    OrderApprovals approvals,
    OrderDues dues,
    IOrderPaymentService payments,
    ReportCustomers customers,
    EntryLines entryLines,
    StockNames names,
    ReportChecks checks,
    CurrencyService currencies) : IOrderReportService
{
    // ── الطلبيات ─────────────────────────────────────────────────────────────

    public async Task<OrdersReport> GetOrdersAsync(OrdersReportFilter f, CancellationToken ct = default)
    {
        var lines = await orderLines.LoadAsync(f.Readiness == OrderReadiness.Any ? f : f with { Direction = OrderDirection.Sales }, ct);
        var rights = await stock.LoadAsync(ct);
        var cardOf = lines.Select(l => l.Stock.Card).DistinctBy(m => m.Id).ToDictionary(m => m.Id);
        var materialIds = cardOf.Keys.ToList();
        var stockOf = (await balances.Query().AsNoTracking().Where(b => materialIds.Contains(b.MaterialId)).ToListAsync(ct)).Where(b => rights.QuantityOf(cardOf[b.MaterialId], 1) != 0)
            .GroupBy(b => (b.MaterialId, b.StoreId)).ToDictionary(g => g.Key, g => g.Sum(b => b.Quantity));
        var approvalOf = await approvals.StatesOfAsync(lines.Select(l => l.Tracked).Distinct().ToDictionary(t => t.Order.Id, t => t.Type.OrderDirection), ct);
        var stores = await names.LoadAsync(StockDimension.Store, ct);

        var chosen = new List<OrderLine>();
        var rows = new List<OrderReportRow>();
        var marks = await checks.LoadAsync(CheckedReport.Orders, f.IsChecked, f.AllUsersChecks, ct);
        foreach (var group in lines.GroupBy(l => l.Tracked).Where(g => marks.IsWanted(g.Key.Order.Id)))
        {
            var (t, own) = (group.Key, group.ToList());
            var stage = StageOf(t, own);
            var daysLate = t.Info.IsActive && own.Exists(l => l.Remaining > Tolerance.Quantity) ? Math.Max(0, (DateTime.Today - t.Info.AgreedDeliveryDate.Date).Days) : 0;
            if ((f.Stage is not null && f.Stage != stage) || (f.LateOnly && daysLate == 0))
                continue;
            own = f.Readiness switch
            {
                OrderReadiness.WholeOrders => own.TrueForAll(l => l.Remaining <= Tolerance.Quantity || IsEnough(l)) && own.Exists(l => l.Remaining > Tolerance.Quantity) ? own : [],
                OrderReadiness.WholeItems => own.FindAll(l => l.Remaining > Tolerance.Quantity && IsEnough(l)),
                OrderReadiness.PartialItems => own.FindAll(l => StockOf(l) > Tolerance.Quantity && !IsEnough(l)),
                _ => own
            };
            if (own.Count == 0)
                continue;
            chosen.AddRange(own);
            var (quantity, fulfilled) = (own.Sum(l => l.Quantity), own.Sum(l => l.Fulfilled));
            rows.Add(new OrderReportRow(t.Order.Id, t.Order.Number, t.Type.Id, OrderLines.TypeName(t), t.Type.OrderDirection, t.Order.Date, t.Order.CustomerId, t.Order.CustomerName,
                t.Order.PaymentMethod, t.Order.BranchId, t.Info.Status, approvalOf[t.Order.Id], stage, t.Info.AgreedDeliveryDate, daysLate, quantity, fulfilled,
                own.Sum(l => l.Divided), own.Sum(l => l.Remaining), Percent(fulfilled, own.Sum(l => l.Own)), own.Sum(l => l.Net), own.Sum(l => l.ValueOf(l.Remaining)), t.Order.Notes,
                f.WithItems ? own.ConvertAll(ToItem) : []) { Check = marks.Of(t.Order.Id) });
        }

        var states = await orderLines.StatesAsync(chosen, ct);
        var all = (Quantity: chosen.Sum(l => l.Own), Fulfilled: chosen.Sum(l => l.Fulfilled));
        return new OrdersReport(states, rows, [.. states.Select(s =>
            {
                var inState = chosen.ConvertAll(l => (Quantity: l.InState(s.Id), Value: l.ValueOf(l.InState(s.Id)), l.Tracked.Order.PaymentMethod));
                var cash = inState.Where(x => x.PaymentMethod == PaymentMethod.Cash).Sum(x => x.Value);
                return new OrderStateTotal(s.Id, inState.Sum(x => x.Quantity), inState.Sum(x => x.Value), cash, inState.Sum(x => x.Value) - cash);
            })],
            all.Quantity, all.Fulfilled, chosen.Sum(l => l.Remaining), Percent(all.Fulfilled, all.Quantity), chosen.Sum(l => l.ValueOf(l.Own)), chosen.Sum(l => l.ValueOf(l.Remaining)));

        decimal StockOf(OrderLine l) => stockOf.GetValueOrDefault((l.Stock.Card.Id, l.Stock.StoreId)) / l.Factor;
        bool IsEnough(OrderLine l) => StockOf(l) >= l.Remaining - Tolerance.Quantity;
        OrderItemRow ToItem(OrderLine l) => new(l.Line.Item.Number, l.Stock.Card.Id, l.Stock.Card.Code, StockKeys.NameOf(l.Stock.Card), StockReportService.LineUnit(f.Unit, l.Stock),
            l.Stock.StoreId, StockReportService.NameOf(stores, l.Stock.StoreId), l.Stock.CostCenterId, l.Quantity, l.Stock.Bonus / l.Factor, l.Fulfilled, l.Divided, l.Remaining,
            l.Stock.UnitPrice * l.Factor, l.Net, l.ValueOf(l.Remaining), StockOf(l), StatesOf([l]), l.Line.Item.Notes);
    }

    internal static decimal Percent(decimal part, decimal whole) => whole == 0 ? 0 : part / whole * 100;

    /// <summary>ما في كل حالة الآن، بوحدة التقرير.</summary>
    internal static List<OrderStateAmount> StatesOf(IEnumerable<OrderLine> lines) =>
        [.. lines.SelectMany(l => l.Line.ByState.Keys.Select(id => (Key: id, Quantity: l.InState(id)))).GroupBy(s => s.Key)
            .Select(g => new OrderStateAmount(g.Key, g.Sum(s => s.Quantity))).Where(s => s.Quantity > Tolerance.Quantity)];

    private static OrderStage StageOf(OrderTracker.Tracked t, List<OrderLine> own) =>
        own.TrueForAll(l => l.Remaining <= Tolerance.Quantity) ? OrderStage.Fulfilled
        : own.TrueForAll(l => t.TypeFlow.Initial is { } initial && Math.Abs(l.InState(initial.Id) - l.Own) <= Tolerance.Quantity) ? OrderStage.NotMoved
        : OrderStage.Partial;

    // ── الزبائن ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CustomerOrdersRow>> GetCustomersAsync(OrderReportFilter f, CancellationToken ct = default)
    {
        var own = (await orderLines.LoadAsync(f, ct)).Where(l => l.Stock.CustomerId != Guid.Empty && l.Tracked.Info.IsActive).ToLookup(l => l.Stock.CustomerId);
        var ids = own.Select(g => g.Key).ToList();
        var cards = await customers.LoadAsync((await customers.SelectAsync(null, null, null, ct)).Where(c => ids.Contains(c.Id)), ct);
        var accountIds = cards.Select(c => c.AccountId).Distinct().ToList();
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var rows = (await entryLines.SelectAsync(new EntryReportFilter(), ct)).Where(r => accountIds.Contains(r.Line.AccountId));
        var balanceOf = (await EntryLines.SumAsync(rows, ct)).GroupBy(s => s.AccountId)
            .ToDictionary(g => g.Key, g => g.Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date)));
        return cards.ConvertAll(c => new CustomerOrdersRow(c.Id, c.Name, c.AccountId, own[c.Id].Select(l => l.Stock.BillId).Distinct().Count(), RemainingOf(c.Id, OrderDirection.Sales),
            RemainingOf(c.Id, OrderDirection.Purchase), balanceOf.GetValueOrDefault(c.AccountId)));

        decimal RemainingOf(Guid id, OrderDirection direction) => own[id].Where(l => l.Tracked.Type.OrderDirection == direction).Sum(l => l.ValueOf(l.Remaining));
    }

    // ── الحركات ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OrderMoveRow>> GetMovesAsync(OrderMovesFilter f, CancellationToken ct = default)
    {
        var lines = await orderLines.LoadAsync(f, ct);
        var nameOf = (await orderLines.StatesAsync(lines, ct)).ToDictionary(s => s.Id, s => s.Name);
        var billIds = lines.SelectMany(l => l.Tracked.Movements).Select(m => m.BillId).Where(id => id != Guid.Empty).Distinct().ToList();
        var numberOf = await bills.Query().Where(b => billIds.Contains(b.Id)).Select(b => new { b.Id, b.Number }).ToDictionaryAsync(b => b.Id, b => (int?)b.Number, ct);
        var result = new List<OrderMoveRow>();
        foreach (var l in lines)
        {
            var (order, reached) = (l.Tracked.Order, new Dictionary<Guid, decimal>());
            var own = l.Tracked.Movements.Where(m => m.OrderItemId == l.Line.Item.Id).OrderBy(m => m.Number).ToList();
            foreach (var m in own.Where(m => m.Quantity > 0))
            {
                reached[m.OrderStateId] = reached.GetValueOrDefault(m.OrderStateId) + m.Quantity;
                var from = own.Find(p => p.IsPairOf(m));
                if ((f.WithoutStart && m.Number == 0) || m.Date.Date < f.MovedFrom?.Date || m.Date.Date > f.MovedTo?.Date
                    || (f.ToStateIds is { Count: > 0 } wanted && !wanted.Contains(m.OrderStateId)))
                    continue;
                result.Add(new OrderMoveRow(order.Id, order.Number, OrderLines.TypeName(l.Tracked), order.Date, order.CustomerName, l.Line.Item.Number, l.Stock.Card.Id, l.Stock.Card.Code,
                    StockKeys.NameOf(l.Stock.Card), StockReportService.LineUnit(f.Unit, l.Stock), l.Quantity, m.Date, from?.OrderStateId,
                    from is null ? "" : nameOf.GetValueOrDefault(from.OrderStateId, ""), m.OrderStateId, nameOf.GetValueOrDefault(m.OrderStateId, ""), m.Quantity / l.Factor,
                    Math.Max(0, l.Quantity - reached[m.OrderStateId] / l.Factor), m.BillId == Guid.Empty ? null : m.BillId, numberOf.GetValueOrDefault(m.BillId), m.Notes));
            }
        }
        return [.. result.OrderBy(r => r.Date)];
    }

    // ── مدة التنفيذ ──────────────────────────────────────────────────────────

    public async Task<OrderLeadTimeReport> GetLeadTimesAsync(OrderReportFilter f, CancellationToken ct = default)
    {
        var lines = await orderLines.LoadAsync(f, ct);
        return new OrderLeadTimeReport(await orderLines.StatesAsync(lines, ct), [.. lines.GroupBy(l => l.Tracked).Select(g =>
        {
            var (t, own) = (g.Key, g.ToDictionary(l => l.Line.Item.Id));
            var arrivals = t.Movements.Where(m => m.Quantity > 0 && own.ContainsKey(m.OrderItemId)).ToList();
            var isFulfilled = own.Values.All(l => l.Remaining <= Tolerance.Quantity);
            var actual = isFulfilled && arrivals.Where(m => t.Progress.IsCompleting(m.OrderStateId)).Select(m => (DateTime?)m.Date).Max() is { } last ? last.Date
                : t.Info.Status is OrderStatus.Finished or OrderStatus.Completed && t.Info.FinishDate != Entity.NoDate ? t.Info.FinishDate.Date : DateTime.Today;
            return new OrderLeadTimeRow(t.Order.Id, t.Order.Number, OrderLines.TypeName(t), t.Order.Date, t.Order.CustomerId, t.Order.CustomerName, t.Info.Status, isFulfilled,
                own.Values.Sum(l => l.Quantity), own.Values.Sum(l => l.Fulfilled), own.Values.Sum(l => l.Remaining), t.Info.AgreedDeliveryDate, DaysTo(t.Info.AgreedDeliveryDate),
                actual, DaysTo(actual), [.. arrivals.GroupBy(m => m.OrderStateId).Select(s =>
                {
                    var (first, latest) = (s.Min(m => m.Date), s.Max(m => m.Date));
                    return new OrderStateTime(s.Key, DaysTo(first), DaysTo(latest), first, latest, s.Sum(m => m.Quantity / own[m.OrderItemId].Factor));
                }).OrderBy(s => s.FirstDate)]);

            int DaysTo(DateTime date) => (date.Date - t.Order.Date.Date).Days;
        })]);
    }

    // ── الوثائق ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OrderDocumentsRow>> GetDocumentsAsync(OrderDocumentsFilter f, CancellationToken ct = default)
    {
        var orders = await TrackAsync(f, ct);
        var ids = orders.ConvertAll(t => t.Order.Id);
        var nameOf = (await documents.Query().AsNoTracking().OrderBy(d => d.Number).ToListAsync(ct)).ToDictionary(d => d.Id, d => LocalName.Of(d.Name, d.LatinName));
        var required = (await typeDocuments.Query().AsNoTracking().Where(d => d.Selected != 0).ToListAsync(ct)).ToLookup(d => d.TypeId, d => d.DocumentId);
        var done = (await achievements.Query().AsNoTracking().Where(a => ids.Contains(a.OrderId)).ToListAsync(ct)).DistinctBy(a => (a.OrderId, a.DocumentId))
            .ToDictionary(a => (a.OrderId, a.DocumentId));
        return [.. orders.Select(t =>
        {
            var marks = required[t.Type.Id].Where(id => nameOf.ContainsKey(id) && (f.DocumentIds is not { Count: > 0 } wanted || wanted.Contains(id))).Select(id =>
            {
                var mark = done.GetValueOrDefault((t.Order.Id, id));
                return new OrderDocumentMark(id, nameOf[id], mark is { Achieved: not 0 }, mark?.Path ?? "");
            }).ToList();
            return new OrderDocumentsRow(t.Order.Id, t.Order.Number, OrderLines.TypeName(t), t.Order.Date, t.Order.CustomerName, t.Info.AgreedDeliveryDate, marks.Count(m => m.IsAchieved), marks);
        }).Where(r => r.Documents.Count > 0 && (f.IsComplete is null || f.IsComplete == (r.Achieved == r.Documents.Count)))];
    }

    // ── الموافقات ────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<WaitingOrderRow>> GetWaitingApprovalsAsync(OrderApprovalsFilter f, CancellationToken ct = default)
    {
        var orders = await TrackAsync(f, ct);
        var loaded = await approvals.LoadAsync(orders.ConvertAll(t => t.Order.Id), ct);
        var stateOf = await approvals.StatesOfAsync(orders.ToDictionary(t => t.Order.Id, t => t.Type.OrderDirection), ct);
        var nameOf = await UserNamesAsync(ct);
        var limits = await access.BillLimitsAsync(ct);
        return [.. orders.Where(t => stateOf[t.Order.Id] is OrderApprovalState.NotApproved or OrderApprovalState.PartiallyApproved).Select(t =>
        {
            var own = loaded[t.Order.Id];
            var waiting = own.Approvers.Where(a => !own.IsApproved(a.Id)).ToList();
            var first = waiting.Min(a => a.Number);
            return new WaitingOrderRow(t.Order.Id, t.Order.Number, OrderLines.TypeName(t), t.Order.Date, t.Order.CustomerName, t.Info.AgreedDeliveryDate, limits.SeesPrices(t.Type.Id, t.Order.Security) ? t.Order.NetTotal : 0,
                own.Approvers.Count, own.Approvers.Count - waiting.Count, [.. waiting.Where(a => f.UserId is null || a.UserId == f.UserId)
                    .Select(a => new WaitingApproval(a.UserId, nameOf.GetValueOrDefault(a.UserId, ""), a.Number, a.Number == first))]);
        }).Where(r => r.Waiting.Count > 0)];
    }

    public async Task<IReadOnlyList<OrderDecisionRow>> GetDecisionsAsync(OrderDecisionsFilter f, CancellationToken ct = default)
    {
        var orders = await TrackAsync(f, ct);
        var loaded = await approvals.LoadAsync(orders.ConvertAll(t => t.Order.Id), ct);
        var nameOf = await UserNamesAsync(ct);
        return [.. orders.SelectMany(t =>
        {
            var own = loaded[t.Order.Id];
            return own.Approvers.Select(a => (a.Id, IsManager: false)).Concat(own.Managers.Select(m => (m.Id, IsManager: true))).SelectMany(a =>
            {
                // القرار الأول برقم 1 دون موافقة هو طلب الموافقة لا رفضها
                IEnumerable<OrderApprovalDecision> made = f.WithHistory ? own.Decisions[a.Id].Where(d => d.IsApproved || d.Number > 1)
                    : OrderApprovalPolicy.Last(own.Decisions[a.Id]) is { IsApproved: true } last ? [last] : [];
                return made.Where(d => f.UserId is null || d.UserId == f.UserId).Select(d => new OrderDecisionRow(t.Order.Id, t.Order.Number, OrderLines.TypeName(t), t.Order.Date,
                    t.Order.CustomerName, t.Info.Status, d.OperationTime, d.UserId, nameOf.GetValueOrDefault(d.UserId, ""), a.IsManager, d.AlternativeCardId != Guid.Empty, d.IsApproved,
                    d.ComputerName));
            });
        }).OrderBy(r => r.Time)];
    }

    private async Task<Dictionary<Guid, string>> UserNamesAsync(CancellationToken ct) =>
        await users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);

    /// <summary>الطلبيات التي فيها قلم يحقق الشروط.</summary>
    private async Task<List<OrderTracker.Tracked>> TrackAsync(OrderReportFilter f, CancellationToken ct) => [.. (await orderLines.LoadAsync(f, ct)).Select(l => l.Tracked).Distinct()];

    // ── الدفعات ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OrderPaymentsRow>> GetPaymentsAsync(OrderPaymentsFilter f, CancellationToken ct = default)
    {
        var limits = await access.BillLimitsAsync(ct);
        var orders = (await orderLines.LoadAsync(f with { PaymentMethod = PaymentMethod.Credit }, ct)).GroupBy(l => l.Tracked)
            .Where(g => limits.SeesPrices(g.Key.Type.Id, g.Key.Order.Security)).ToList();
        var dueOf = await dues.LoadAsync(orders.ConvertAll(g => (g.Key.Order, g.Key.Info)), ct);
        var billsOf = orders.ToDictionary(g => g.Key.Order.Id, g => BillIdsOf(g.Key));
        var billIds = billsOf.Values.SelectMany(ids => ids).Distinct().ToList();
        var netOf = await bills.Query().IgnoreAutoIncludes().Where(b => billIds.Contains(b.Id)).Select(b => new { b.Id, b.BillTypeId, b.Security, Net = b.Total - b.TotalDiscount + b.TotalExtra + b.Vat })
            .ToDictionaryAsync(b => b.Id, b => limits.SeesPrices(b.BillTypeId, b.Security) ? b.Net : 0, ct);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        return [.. orders.Select(g =>
        {
            var (t, own) = (g.Key, dueOf[g.Key.Order.Id]);
            var (net, paid) = (own.Sum(d => d.Value), own.Sum(d => d.Settled));
            var state = net - paid <= Tolerance.Price ? SettlementState.Settled : paid > Tolerance.Price ? SettlementState.Partial : SettlementState.Open;
            return new OrderPaymentsRow(t.Order.Id, t.Order.Number, OrderLines.TypeName(t), t.Type.OrderDirection, t.Order.Date, t.Order.CustomerId, t.Order.CustomerName,
                StageOf(t, [.. g]), In(net), In(paid), In(billsOf[t.Order.Id].Sum(id => netOf.GetValueOrDefault(id))), state,
                own.Where(d => d.State != SettlementState.Settled).Select(d => (DateTime?)d.Date).Min());

            decimal In(decimal amount) => convert(amount, t.Order.CurrencyId, t.Order.CurrencyRate, t.Order.Date);
        }).Where(r => f.States is not { Count: > 0 } wanted || wanted.Contains(r.State))];
    }

    /// <summary>الفواتير المولّدة من الطلبية، دون المناقلات.</summary>
    private static List<Guid> BillIdsOf(OrderTracker.Tracked t)
    {
        var billing = t.TypeFlow.Steps.Where(s => s.State.Operation == OrderStateOperation.Bill).Select(s => s.State.Id).ToHashSet();
        return [.. t.Movements.Where(m => m.BillId != Guid.Empty && m.Quantity > 0 && billing.Contains(m.OrderStateId)).Select(m => m.BillId).Distinct()];
    }

    public async Task<OrderCashFlowReport> GetCashFlowAsync(OrderCashFlowFilter f, CancellationToken ct = default)
    {
        if (f is not { From: { } from, To: { } to })
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        var periods = ReportPeriods.Split(f.Period, from, to, await options.GetFirstDayOfWeekAsync(ct));
        var due = (await payments.GetListAsync(new OrderDueFilter { To = to, Direction = f.Direction, OrderTypeId = f.OrderTypeId, CustomerId = f.CustomerId }, ct))
            .Select(d => (Period: periods.FindLastIndex(p => p.Start <= d.DueDate.Date), IsReceipt: d.Direction == OrderDirection.Sales, d.Remaining)).ToList();
        var cumulative = 0m;
        var rows = periods.Select((p, i) =>
        {
            var (receipts, paid) = (Sum(i, true), Sum(i, false));
            return new OrderCashPeriod(i + 1, p.Start, p.End, receipts, paid, cumulative += receipts - paid);
        }).ToList();
        return new OrderCashFlowReport(rows, rows.Sum(r => r.Receipts), rows.Sum(r => r.Payments), Sum(-1, true) - Sum(-1, false));

        decimal Sum(int period, bool isReceipt) => due.Where(d => d.Period == period && d.IsReceipt == isReceipt).Sum(d => d.Remaining);
    }

    // ── الطلبية وفواتيرها ────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OrderBillRow>> GetBillsAsync(Guid orderId, ReportUnit unit = ReportUnit.Default, Guid? currencyId = null, CancellationToken ct = default)
    {
        var t = await tracker.GetAsync(orderId, ct, DocumentAccess.BrowseOf);
        var limits = await access.BillLimitsAsync(ct);
        var billIds = BillIdsOf(t);
        var found = await (await access.VisibleAsync(bills.Query(), ct)).AsNoTracking().Where(b => billIds.Contains(b.Id)).OrderBy(b => b.Date).ThenBy(b => b.Number).ToListAsync(ct);
        var typeOf = await types.LoadRequiredAsync(found.Select(b => b.BillTypeId).Append(t.Type.Id), ct);
        var cards = await materials.LoadRequiredAsync(found.Append(t.Order).SelectMany(b => b.Items).Select(i => i.MaterialId), ct);
        var convert = await currencies.ConverterAsync(currencyId, ct);
        return [ToRow(t.Order, true), .. found.Select(b => ToRow(b, false))];

        OrderBillRow ToRow(Bill bill, bool isOrder)
        {
            var type = typeOf[bill.BillTypeId];
            var items = bill.Items.OrderBy(i => i.Number).Select(i =>
            {
                var line = OrderLines.ToStock(bill, type, i, cards[i.MaterialId], OrderLines.PricesOf(bill, limits, convert));
                var factor = StockLines.FactorOf(unit, line);
                return new OrderBillItemRow(line.Card.Id, line.Card.Code, StockKeys.NameOf(line.Card), StockReportService.LineUnit(unit, line), line.Quantity / factor, line.Bonus / factor,
                    line.UnitPrice * factor, line.Value - line.Discount + line.Extra + line.Vat);
            }).ToList();
            return new OrderBillRow(bill.Id, isOrder, bill.Number, LocalName.Of(type.Name, type.LatinName), bill.Date, items.Sum(i => i.Quantity), items.Sum(i => i.Net), bill.Notes, items);
        }
    }
}
