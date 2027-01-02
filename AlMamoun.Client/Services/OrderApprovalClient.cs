using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderApprovalClient(AlMamounConnection api) : IOrderApprovalService
{
    public Task<OrderApprovalsResponse> GetAsync(Guid orderId, CancellationToken ct = default) =>
        api.GetAsync<OrderApprovalsResponse>($"api/orders/{orderId}/approvals", ct);

    public Task<OrderApprovalState> DecideAsync(Guid orderId, OrderApprovalRequest request, CancellationToken ct = default) =>
        api.PostAsync<OrderApprovalState>($"api/orders/{orderId}/approvals", ct, request);

    public Task ResetAsync(Guid orderId, CancellationToken ct = default) => api.PostAsync($"api/orders/{orderId}/approvals/reset", ct);

    public Task<int> SyncAsync(OrderApprovalSyncRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>("api/orders/approvals/sync", ct, request);
}
