using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Orders;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Orders;

/// <summary>دفعات الطلبيات الآجلة وما سُدّد منها. الدفعة الواحدة معرّفها معرّف معلومات الطلبية. المصدر: vwOrderPayments.</summary>
public sealed class OrderDues(IRepository<OrderPayment> payments, IRepository<DebtSettlement> settlements)
{
    /// <param name="Value">بالعملة الأساسية.</param>
    internal sealed record Due(Guid Id, int Number, DateTime Date, decimal Percentage, decimal Value, decimal Settled)
    {
        public decimal Remaining => Value - Settled;
        public SettlementState State => Remaining <= Tolerance.Price ? SettlementState.Settled : Settled > Tolerance.Price ? SettlementState.Partial : SettlementState.Open;
    }

    internal async Task<IReadOnlyList<Due>> LoadAsync(Bill order, OrderInfo info, CancellationToken ct) => (await LoadAsync([(order, info)], ct))[order.Id];

    internal async Task<Dictionary<Guid, IReadOnlyList<Due>>> LoadAsync(IReadOnlyCollection<(Bill Order, OrderInfo Info)> orders, CancellationToken ct)
    {
        var credit = orders.Where(o => o.Order.PaymentMethod == PaymentMethod.Credit).ToList();
        var orderIds = credit.ConvertAll(o => o.Order.Id);
        var rows = (await payments.Query().AsNoTracking().Where(p => orderIds.Contains(p.OrderId)).ToListAsync(ct)).OrderBy(p => p.Number).ToLookup(p => p.OrderId);
        var ids = credit.Select(o => o.Info.Id).Concat(rows.SelectMany(g => g).Select(p => p.Id)).ToList();
        var settled = await SettledAsync(ids, ct);
        var result = orders.ToDictionary(o => o.Order.Id, _ => (IReadOnlyList<Due>)[]);
        foreach (var (order, info) in credit)
            result[order.Id] = rows[order.Id].Any()
                ? [.. rows[order.Id].Select(p => new Due(p.Id, p.Number, info.PaymentRule == OrderPaymentRule.Installments ? p.PayDate : info.SinglePaymentDate,
                    p.Percentage, p.Value, settled.GetValueOrDefault(p.Id)))]
                : [new Due(info.Id, 1, info.SinglePaymentDate, 100, order.NetTotal, settled.GetValueOrDefault(info.Id))];
        return result;
    }

    private async Task<Dictionary<Guid, decimal>> SettledAsync(List<Guid> ids, CancellationToken ct) =>
        (await settlements.Query().AsNoTracking().Where(s => ids.Contains(s.DebtLineId) || ids.Contains(s.PaymentLineId)).ToListAsync(ct))
            .Select(s => ids.Contains(s.DebtLineId) ? (Id: s.DebtLineId, s.Value) : (Id: s.PaymentLineId, Value: s.TakenFromPayment))
            .GroupBy(s => s.Id).ToDictionary(g => g.Key, g => g.Sum(s => s.Value));

    /// <summary>كل ما رُبط بدفعات الطلبية. المصدر: prcGetOrderAttachedPays.</summary>
    internal async Task<List<DebtSettlement>> GetSettlementsAsync(Guid orderId, Guid infoId, CancellationToken ct) =>
        await settlements.Query().Where(s => s.DebtLineId == infoId || s.PaymentLineId == infoId
            || payments.Query().Any(p => p.OrderId == orderId && (p.Id == s.DebtLineId || p.Id == s.PaymentLineId))).ToListAsync(ct);

    /// <summary>بعد تعديل الطلبية: تبقى حصص الدفعات من صافيها الجديد، ولا ينقص عما سُدّد منها.</summary>
    internal async Task FollowAsync(Bill order, OrderInfo info, CancellationToken ct)
    {
        var rows = await payments.Query().Where(p => p.OrderId == order.Id).ToListAsync(ct);
        if (order.PaymentMethod != PaymentMethod.Credit)
        {
            if ((await GetSettlementsAsync(order.Id, info.Id, ct)).Count > 0)
                throw new DomainException("OrderPaymentsLinked", Messages.OrderPaymentsLinked, order.Number);
            payments.RemoveRange(rows);
            info.SetPaymentRule(OrderPaymentRule.OnOrderDate);
            return;
        }
        if (rows.Count > 0)
            OrderPayment.Rescale(rows, order.NetTotal);
        var values = rows.Count > 0 ? rows.ToDictionary(p => p.Id, p => p.Value) : new() { [info.Id] = order.NetTotal };
        var settled = await SettledAsync([.. values.Keys], ct);
        if (settled.Any(s => s.Value > values[s.Key] + Tolerance.Price))
            throw new DomainException("OrderPaymentsLinked", Messages.OrderPaymentsLinked, order.Number);
    }
}
