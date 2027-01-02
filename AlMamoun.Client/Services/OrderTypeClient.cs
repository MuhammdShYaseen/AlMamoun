using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderTypeClient(AlMamounConnection api) : IOrderTypeService
{
    public Task<IReadOnlyList<OrderTypeResponse>> GetAllAsync(OrderDirection? direction = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderTypeResponse>>("api/order-types" + new Query().Add("direction", direction), ct);

    public Task<OrderTypeDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<OrderTypeDetails>($"api/order-types/{id}", ct);

    public Task<Guid> CreateAsync(OrderTypeRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/order-types", ct, request);

    public Task UpdateAsync(Guid id, OrderTypeRequest request, CancellationToken ct = default) => api.PutAsync($"api/order-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/order-types/{id}", ct);
}
