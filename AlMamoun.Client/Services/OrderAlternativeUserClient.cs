using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderAlternativeUserClient(AlMamounConnection api) : IOrderAlternativeUserService
{
    public Task<IReadOnlyList<OrderAlternativeUserResponse>> GetAllAsync(Guid? userId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderAlternativeUserResponse>>("api/order-alternative-users" + new Query().Add("userId", userId), ct);

    public Task<Guid> CreateAsync(OrderAlternativeUserRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/order-alternative-users", ct, request);

    public Task UpdateAsync(Guid id, OrderAlternativeUserRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/order-alternative-users/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/order-alternative-users/{id}", ct);
}
