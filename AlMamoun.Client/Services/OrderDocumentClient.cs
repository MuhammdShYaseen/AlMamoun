using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderDocumentClient(AlMamounConnection api) : IOrderDocumentService
{
    public Task<IReadOnlyList<OrderDocumentResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderDocumentResponse>>("api/order-documents", ct);

    public Task<Guid> CreateAsync(OrderDocumentRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/order-documents", ct, request);

    public Task UpdateAsync(Guid id, OrderDocumentRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/order-documents/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/order-documents/{id}", ct);
}
