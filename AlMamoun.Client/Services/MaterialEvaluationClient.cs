using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class MaterialEvaluationClient(AlMamounConnection api) : IMaterialEvaluationService
{
    public Task<IReadOnlyList<MaterialEvaluationResponse>> GetListAsync(MaterialEvaluationFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialEvaluationResponse>>("api/material-evaluations" + new Query().Add(filter), ct);

    public Task<MaterialEvaluationResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<MaterialEvaluationResponse>($"api/material-evaluations/{id}", ct);

    public Task<Guid> CreateAsync(MaterialEvaluationRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/material-evaluations", ct, request);

    public Task UpdateAsync(Guid id, MaterialEvaluationRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/material-evaluations/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/material-evaluations/{id}", ct);
}
