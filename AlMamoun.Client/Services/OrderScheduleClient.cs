using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderScheduleClient(AlMamounConnection api) : IOrderScheduleService
{
    public Task<IReadOnlyList<OrderStageResponse>> GetAsync(Guid orderId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderStageResponse>>($"api/orders/{orderId}/schedule", ct);

    public Task SetAsync(Guid orderId, IReadOnlyList<OrderStageRequest> stages, CancellationToken ct = default) =>
        api.PutAsync($"api/orders/{orderId}/schedule", ct, stages);

    public Task<IReadOnlyList<OrderDelayRow>> CalculateDelaysAsync(OrderDelayRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<OrderDelayRow>>("api/orders/delays/calculate", ct, request);

    public Task<IReadOnlyList<OrderDelayRow>> GetDelaysAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderDelayRow>>("api/orders/delays", ct);
}
