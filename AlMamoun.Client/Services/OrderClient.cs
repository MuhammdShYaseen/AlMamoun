using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderClient(AlMamounConnection api) : IOrderService
{
    public Task<PagedResult<OrderSummary>> GetListAsync(OrderFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<OrderSummary>>("api/orders" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<OrderDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<OrderDetails>($"api/orders/{id}", ct);

    public Task<OrderNode> GetTreeAsync(Guid id, CancellationToken ct = default) => api.GetAsync<OrderNode>($"api/orders/{id}/tree", ct);

    public Task<SaveResult> CreateAsync(OrderRequest request, CancellationToken ct = default) => api.PostAsync<SaveResult>("api/orders", ct, request);

    public Task<SaveResult> UpdateAsync(Guid id, OrderRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/orders/{id}", ct, request);

    public Task UpdateInfoAsync(Guid id, OrderInfoRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/orders/{id}/info", ct, request);

    public Task UpdateDocumentsAsync(Guid id, IReadOnlyList<OrderDocumentUpdate> documents, CancellationToken ct = default) =>
        api.PutAsync($"api/orders/{id}/documents", ct, documents);

    public Task<SaveResult> DivideAsync(Guid id, OrderDivideRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/orders/{id}/divide", ct, request);

    public Task FinishAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/orders/{id}/finish", ct);

    public Task CancelAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/orders/{id}/cancel", ct);

    public Task ReopenAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/orders/{id}/reopen", ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/orders/{id}", ct);
}
