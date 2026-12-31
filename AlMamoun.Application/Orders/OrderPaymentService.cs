using AlMamoun.Application.Payments;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>استحقاق الطلبيات الآجلة ودفعاتها. المصدر: repOrderPayTerms و prcGetMaturityOrders وقسم الطلبيات من prcEntry_ConnectDebtPay.</summary>
public sealed class OrderPaymentService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderPayment> payments,
    IRepository<DebtSettlement> settlements,
    IRepository<BillTypeMaturityAlert> alerts,
    OrderTracker tracker,
    OrderDues dues,
    DocumentAccess access,
    DebtSettlementService debtSettlements,
    IUnitOfWork unitOfWork) : IOrderPaymentService
{
    public async Task<OrderPaymentPlan> GetAsync(Guid orderId, CancellationToken ct = default)
    {
        var t = await tracker.GetAsync(orderId, ct, DocumentAccess.BrowseOf, _ => PermissionOperation.ReadPrice);
        var (order, info) = (t.Order, t.Info);
        return new OrderPaymentPlan(info.PaymentRule, info.PaymentDateField, info.PaymentDays, info.PaymentDate == Entity.NoDate ? null : info.PaymentDate,
            order.PaymentMethod == PaymentMethod.Credit, order.NetTotal, order.CurrencyRate,
            [.. (await dues.LoadAsync(order, info, ct)).Select(d => new OrderPaymentResponse(d.Number, d.Date, d.Percentage, d.Value, d.Settled, d.State))]);
    }

    public Task SetAsync(Guid orderId, OrderPaymentPlanRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(orderId, ct, DocumentAccess.ModifyOf);
            EnsureCredit(t.Order);
            if ((await dues.GetSettlementsAsync(orderId, t.Info.Id, ct)).Count > 0)
                throw new DomainException("OrderPaymentsLinked", Messages.OrderPaymentsLinked, t.Order.Number);
            t.Info.SetPaymentRule(request.Rule, request.DateField, request.Days, request.Date);
            payments.RemoveRange(await payments.Query().Where(p => p.OrderId == orderId).ToListAsync(ct));
            if (request.Rule == OrderPaymentRule.Installments)
                await payments.AddRangeAsync(OrderPayment.Plan(orderId, t.Order.NetTotal,
                    (request.Installments ?? []).Select(i => (i.Date, i.Percentage, i.Value * t.Order.CurrencyRate))), ct);
            return true;
        }, ct);

    private static void EnsureCredit(Bill order)
    {
        if (order.PaymentMethod != PaymentMethod.Credit)
            throw new DomainException("OrderPaymentsCredit", Messages.OrderPaymentsNeedCredit, order.Number);
    }

    // ── الربط ────────────────────────────────────────────────────────────────

    /// <summary>دفعات الطلبية كديون على حساب زبونها، وجهة السطر الذي يسددها.</summary>
    private async Task<(List<(int Number, DebtLine Line)> Debts, bool PaidByDebit, Guid AccountId)> LoadDebtsAsync(Guid orderId, CancellationToken ct)
    {
        var t = await tracker.GetAsync(orderId, ct, DocumentAccess.ModifyOf);
        EnsureCredit(t.Order);
        if (t.Info.IsCancelled)
            t.Info.EnsureActive();
        var (currencyId, rate) = await debtSettlements.GetRateAsync(t.Order, ct);
        return ([.. (await dues.LoadAsync(t.Order, t.Info, ct)).OrderBy(d => d.Date).ThenBy(d => d.Number)
            .Select(d => (d.Number, new DebtLine(d.Id, currencyId, rate, d.Remaining, Guid.Empty)))], t.Type.OrderDirection == OrderDirection.Purchase, t.Order.CustomerAccountId);
    }

    public Task<Guid> SettleAsync(Guid orderId, OrderSettlementRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (debts, paidByDebit, accountId) = await LoadDebtsAsync(orderId, ct);
            var debt = debts.Find(d => d.Number == request.PaymentNumber).Line
                ?? throw new DomainException("OrderPayment", Messages.OrderPaymentNotFound, request.PaymentNumber);
            var payment = await debtSettlements.GetOpenLineAsync(request.EntryLineId, ct);
            if (payment.AccountId != accountId)
                throw new DomainException("SettlementAccounts", Messages.SettlementAccounts);
            if (payment.IsDebit != paidByDebit)
                throw new DomainException("SettlementSides", Messages.SettlementSides);
            var settlement = DebtSettlement.Match(debt, payment.Line, request.Value)?.OnOrderPayment()
                ?? throw new DomainException("SettlementNothingLeft", Messages.SettlementNothingLeft);
            await settlements.AddAsync(settlement, ct);
            return settlement.Id;
        }, ct);

    public Task<AutoSettlementResult> SettleAutomaticallyAsync(Guid orderId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (debts, paidByDebit, accountId) = await LoadDebtsAsync(orderId, ct);
            var created = DebtSettlement.MatchInOrder([.. debts.Select(d => d.Line).Where(l => l.IsOpen)], await debtSettlements.GetOpenLinesAsync(accountId, paidByDebit, ct));
            await settlements.AddRangeAsync(created.Select(s => s.OnOrderPayment()), ct);
            return new AutoSettlementResult(created.Count, created.Sum(s => s.Value));
        }, ct);

    // المصدر: prcDeleteOrderAttachedPays
    public Task<int> DeleteSettlementsAsync(Guid orderId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(orderId, ct, DocumentAccess.ModifyOf);
            var linked = await dues.GetSettlementsAsync(orderId, t.Info.Id, ct);
            settlements.RemoveRange(linked);
            return linked.Count;
        }, ct);

    // ── القائمة والتنبيه ─────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OrderDueRow>> GetListAsync(OrderDueFilter filter, CancellationToken ct = default)
    {
        var states = filter.States is { Count: > 0 } wanted ? wanted : [SettlementState.Open, SettlementState.Partial];
        return [.. (await LoadAsync(filter, null, ct)).Where(r => states.Contains(r.State)
            && (filter.From is null || r.DueDate >= filter.From.Value.Date) && (filter.To is null || r.DueDate <= filter.To.Value.Date))];
    }

    // المصدر: prcGetMaturityOrders
    public async Task<IReadOnlyList<OrderDueRow>> GetAlertsAsync(CancellationToken ct = default)
    {
        var daysOf = (await alerts.Query().AsNoTracking().Where(a => a.IsChecked == 1).ToListAsync(ct)).DistinctBy(a => a.BillTypeId)
            .ToDictionary(a => a.BillTypeId, a => a.DaysCount);
        return daysOf.Count == 0 ? []
            : [.. (await LoadAsync(new OrderDueFilter(), [.. daysOf.Keys], ct)).Where(r => r.State != SettlementState.Settled && r.DaysLeft <= daysOf[r.OrderTypeId])];
    }

    private async Task<IEnumerable<OrderDueRow>> LoadAsync(OrderDueFilter f, List<Guid>? typeIds, CancellationToken ct)
    {
        var limits = await access.BillLimitsAsync(ct);
        var visible = await access.VisibleAsync(bills.Query(), ct);
        var found = await (
            from b in visible.AsNoTracking().IgnoreAutoIncludes()
            join i in infos.Query().AsNoTracking() on b.Id equals i.OrderId
            join t in types.Query().AsNoTracking() on b.BillTypeId equals t.Id
            where b.PaymentMethod == PaymentMethod.Credit && (i.CancelledFlag == "" || i.CancelledFlag == "0")
                && ((t.Group == BillTypeGroup.SalesOrder && f.Direction != OrderDirection.Purchase)
                    || (t.Group == BillTypeGroup.PurchaseOrder && f.Direction != OrderDirection.Sales))
                && (f.OrderTypeId == null || t.Id == f.OrderTypeId) && (f.CustomerId == null || b.CustomerId == f.CustomerId)
                && (typeIds == null || typeIds.Contains(t.Id))
            select new { Order = b, Info = i, Type = t }).ToListAsync(ct);
        found = [.. found.DistinctBy(x => x.Order.Id).Where(x => limits.SeesPrices(x.Type.Id, x.Order.Security))];
        var dueOf = await dues.LoadAsync(found.ConvertAll(x => (x.Order, x.Info)), ct);
        return found.SelectMany(x => dueOf[x.Order.Id].Select(d => new OrderDueRow(x.Order.Id, x.Order.Number, x.Type.Id, LocalName.Of(x.Type.Name, x.Type.LatinName),
                x.Type.OrderDirection, x.Order.CustomerId, x.Order.CustomerName, d.Number, dueOf[x.Order.Id].Count, d.Date, (d.Date.Date - DateTime.Today).Days, d.Value,
                d.Settled, d.State)))
            .OrderBy(r => r.DueDate).ThenBy(r => r.OrderNumber).ThenBy(r => r.PaymentNumber);
    }
}
