using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Orders;

/// <summary>كمية تأخرت. المصدر: CalculateOrdersDelays.</summary>
/// <param name="StateId">الحالة التي كان يجب أن تتجاوزها، أو فارغ للتأخر عن موعد التسليم.</param>
/// <param name="IsPartiallyPassed">تجاوزها جزء من المادة.</param>
public sealed record OrderDelay(Guid OrderId, Guid StateId, Guid MaterialId, int Days, decimal Quantity, bool IsPartiallyPassed)
{
    /// <summary>
    /// تأخر مراحل الطلبية: ما لم يتجاوز كل حالة حتى نهاية مدتها، وما لم يصل إلى الأخيرة.
    /// الأصل يحسب الفرق بين ما دخل الحالة وما خرج منها، فيفوته ما لم يصل إليها أصلاً، ويعدّ ما وصل إلى الأخيرة متأخراً.
    /// </summary>
    /// <param name="flow">حالات الجدول.</param>
    /// <param name="stateOf">كل حالات النمط.</param>
    public static IEnumerable<OrderDelay> OfStages(
        Bill order, OrderSchedule schedule, OrderStateFlow flow, OrderProgress progress, IReadOnlyList<OrderItemMovement> movements,
        Func<Guid, OrderState?> stateOf, DateTime asOf)
    {
        var until = movements.Where(m => m.Date.Date <= asOf.Date).ToLookup(m => m.OrderItemId);
        foreach (var stage in schedule.Items.Where(i => i.EndDate.Date < asOf.Date).OrderBy(i => i.Order))
        {
            if (stateOf(stage.StateId) is not { } state)
                continue;
            foreach (var material in progress.Lines.GroupBy(l => l.Item.MaterialId))
            {
                var passed = material.Sum(l => until[l.Item.Id].Where(m => IsPast(stateOf(m.OrderStateId))).Sum(m => m.Quantity));
                var late = material.Sum(l => l.Item.Quantity - l.Divided) - passed;
                if (late > Tolerance.Quantity)
                    yield return new OrderDelay(order.Id, state.Id, material.Key, (asOf.Date - stage.EndDate.Date).Days, late, passed > Tolerance.Quantity);
            }

            bool IsPast(OrderState? s) => s is not null && (s.Sequence > state.Sequence || (s.Id == state.Id && state.Id == flow.Final?.Id));
        }
    }

    /// <summary>تأخر الطلبية المفتوحة عن موعد التسليم المتفق عليه، أو null.</summary>
    public static OrderDelay? OfDelivery(Bill order, OrderInfo info, OrderProgress progress, DateTime asOf)
    {
        var days = (asOf.Date - info.AgreedDeliveryDate.Date).Days;
        var left = progress.Lines.Sum(l => l.Item.Quantity - l.Divided - progress.Achieved(l));
        return days > 0 && left > Tolerance.Quantity
            ? new OrderDelay(order.Id, Guid.Empty, Guid.Empty, days, left, progress.Lines.Any(l => progress.Achieved(l) > Tolerance.Quantity)) : null;
    }
}
