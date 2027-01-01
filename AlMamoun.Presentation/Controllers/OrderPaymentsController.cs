using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>استحقاق الطلبيات الآجلة ودفعاتها المجدولة. إعداد التنبيه لكل نمط: due-bills/alerts/settings?ofOrders=true.</summary>
[ApiController, Screen]
[Route("api/orders")]
public sealed class OrderPaymentsController(IOrderPaymentService service) : ControllerBase
{
    /// <summary>شرط دفع الطلبية ودفعاتها وما سُدّد منها.</summary>
    [HttpGet("{orderId:guid}/payments")]
    public Task<OrderPaymentPlan> Get(Guid orderId, CancellationToken ct) =>
        service.GetAsync(orderId, ct);

    /// <summary>استبدال شرط الدفع ودفعاته. يُرفض إذا رُبطت بها دفعات.</summary>
    [HttpPut("{orderId:guid}/payments")]
    public Task Set(Guid orderId, OrderPaymentPlanRequest request, CancellationToken ct) =>
        service.SetAsync(orderId, request, ct);

    /// <summary>ربط سند أو قيد بدفعة من الطلبية. تعيد معرّف الربط.</summary>
    [HttpPost("{orderId:guid}/payments/settlements")]
    public Task<Guid> Settle(Guid orderId, OrderSettlementRequest request, CancellationToken ct) =>
        service.SettleAsync(orderId, request, ct);

    /// <summary>ربط ما لم يُربط على حساب زبون الطلبية بدفعاتها، الأقدم أولاً.</summary>
    [HttpPost("{orderId:guid}/payments/settlements/auto")]
    public Task<AutoSettlementResult> SettleAutomatically(Guid orderId, CancellationToken ct) =>
        service.SettleAutomaticallyAsync(orderId, ct);

    /// <summary>فك كل ما رُبط بدفعات الطلبية. تعيد عدده.</summary>
    [HttpDelete("{orderId:guid}/payments/settlements")]
    public Task<int> DeleteSettlements(Guid orderId, CancellationToken ct) =>
        service.DeleteSettlementsAsync(orderId, ct);

    /// <summary>دفعات الطلبيات الآجلة غير الملغاة، الأقرب استحقاقاً أولاً.</summary>
    [HttpGet("payments")]
    public Task<IReadOnlyList<OrderDueRow>> GetList([FromQuery] OrderDueFilter filter, CancellationToken ct) =>
        service.GetListAsync(filter, ct);

    /// <summary>الدفعات التي حل موعد التنبيه إليها.</summary>
    [HttpGet("payments/alerts")]
    public Task<IReadOnlyList<OrderDueRow>> GetAlerts(CancellationToken ct) =>
        service.GetAlertsAsync(ct);
}
