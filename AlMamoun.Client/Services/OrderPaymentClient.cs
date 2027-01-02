using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Client.Services;

internal sealed class OrderPaymentClient(AlMamounConnection api) : IOrderPaymentService
{
    public Task<OrderPaymentPlan> GetAsync(Guid orderId, CancellationToken ct = default) =>
        api.GetAsync<OrderPaymentPlan>($"api/orders/{orderId}/payments", ct);

    public Task SetAsync(Guid orderId, OrderPaymentPlanRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/orders/{orderId}/payments", ct, request);

    public Task<Guid> SettleAsync(Guid orderId, OrderSettlementRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/orders/{orderId}/payments/settlements", ct, request);

    public Task<AutoSettlementResult> SettleAutomaticallyAsync(Guid orderId, CancellationToken ct = default) =>
        api.PostAsync<AutoSettlementResult>($"api/orders/{orderId}/payments/settlements/auto", ct);

    public Task<int> DeleteSettlementsAsync(Guid orderId, CancellationToken ct = default) =>
        api.DeleteAsync<int>($"api/orders/{orderId}/payments/settlements", ct);

    public Task<IReadOnlyList<OrderDueRow>> GetListAsync(OrderDueFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderDueRow>>("api/orders/payments" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderDueRow>> GetAlertsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderDueRow>>("api/orders/payments/alerts", ct);
}
