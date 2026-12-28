using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>استحقاق الطلبيات الآجلة ودفعاتها المجدولة، وربط الدفعات المقدمة بها.</summary>
public interface IOrderPaymentService
{
    Task<OrderPaymentPlan> GetAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>استبدال شرط الدفع ودفعاته. يُرفض إذا رُبطت بها دفعات.</summary>
    Task SetAsync(Guid orderId, OrderPaymentPlanRequest request, CancellationToken ct = default);

    /// <summary>ربط سند أو قيد بدفعة من الطلبية. تعيد معرّف الربط.</summary>
    Task<Guid> SettleAsync(Guid orderId, OrderSettlementRequest request, CancellationToken ct = default);

    /// <summary>ربط ما لم يُربط على حساب زبون الطلبية بدفعاتها، الأقدم أولاً.</summary>
    Task<AutoSettlementResult> SettleAutomaticallyAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>فك كل ما رُبط بدفعات الطلبية. تعيد عدده.</summary>
    Task<int> DeleteSettlementsAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>دفعات الطلبيات الآجلة غير الملغاة، الأقرب استحقاقاً أولاً.</summary>
    Task<IReadOnlyList<OrderDueRow>> GetListAsync(OrderDueFilter filter, CancellationToken ct = default);

    /// <summary>الدفعات التي حل موعد التنبيه إليها، من الأنماط المفعّل تنبيهها.</summary>
    Task<IReadOnlyList<OrderDueRow>> GetAlertsAsync(CancellationToken ct = default);
}
