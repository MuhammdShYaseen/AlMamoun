using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderStateClient(AlMamounConnection api) : IOrderStateService
{
    public Task<IReadOnlyList<OrderStateResponse>> GetAllAsync(OrderDirection? direction = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderStateResponse>>("api/order-states" + new Query().Add("direction", direction), ct);

    public Task<OrderStateResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<OrderStateResponse>($"api/order-states/{id}", ct);

    public Task<Guid> CreateAsync(OrderStateRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/order-states", ct, request);

    public Task UpdateAsync(Guid id, OrderStateRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/order-states/{id}", ct, request);

    public Task SetSequenceAsync(OrderStateSequenceRequest request, CancellationToken ct = default) =>
        api.PutAsync("api/order-states/sequence", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/order-states/{id}", ct);
}
