using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class PurchasePlanClient(AlMamounConnection api) : IPurchasePlanService
{
    public Task<IReadOnlyList<PurchaseCandidate>> GetCandidatesAsync(PurchaseCandidateFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PurchaseCandidate>>("api/purchase-plans/candidates" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<PurchasePlanSummary>> GetAllAsync(Guid? supplierId = null, bool? isOrdered = null, Guid? salesOrderId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PurchasePlanSummary>>("api/purchase-plans" + new Query().Add("supplierId", supplierId).Add("isOrdered", isOrdered)
            .Add("salesOrderId", salesOrderId), ct);

    public Task<PurchasePlanDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<PurchasePlanDetails>($"api/purchase-plans/{id}", ct);

    public Task<Guid> CreateAsync(PurchasePlanRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/purchase-plans", ct, request);

    public Task UpdateAsync(Guid id, PurchasePlanRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/purchase-plans/{id}", ct, request);

    public Task RecalculateAsync(Guid id, bool perStore = false, CancellationToken ct = default) =>
        api.PostAsync($"api/purchase-plans/{id}/recalculate" + new Query().Add("perStore", perStore), ct);

    public Task<SaveResult> GenerateOrderAsync(Guid id, PurchasePlanOrderRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/purchase-plans/{id}/order", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/purchase-plans/{id}", ct);
}
