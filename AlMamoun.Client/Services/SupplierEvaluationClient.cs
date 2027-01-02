using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class SupplierEvaluationClient(AlMamounConnection api) : ISupplierEvaluationService
{
    public Task<IReadOnlyList<EvaluationCriterionResponse>> GetCriteriaAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<EvaluationCriterionResponse>>("api/supplier-evaluations/criteria", ct);

    public Task<Guid> CreateCriterionAsync(EvaluationCriterionRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/supplier-evaluations/criteria", ct, request);

    public Task UpdateCriterionAsync(Guid id, EvaluationCriterionRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/supplier-evaluations/criteria/{id}", ct, request);

    public Task DeleteCriterionAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/supplier-evaluations/criteria/{id}", ct);

    public Task<IReadOnlyList<SupplierEvaluationResponse>> GetListAsync(SupplierEvaluationFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SupplierEvaluationResponse>>("api/supplier-evaluations" + new Query().Add(filter), ct);

    public Task<SupplierEvaluationResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<SupplierEvaluationResponse>($"api/supplier-evaluations/{id}", ct);

    public Task<Guid> CreateAsync(SupplierEvaluationRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/supplier-evaluations", ct, request);

    public Task UpdateAsync(Guid id, SupplierEvaluationRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/supplier-evaluations/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/supplier-evaluations/{id}", ct);
}
