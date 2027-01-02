using AlMamoun.Contracts.DTOs.Costing;

namespace AlMamoun.Client.Services;

internal sealed class MaterialRecostClient(AlMamounConnection api) : IMaterialRecostService
{
    public Task<PagedResult<MaterialRecostSummary>> GetListAsync(DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MaterialRecostSummary>>("api/material-recosts" + new Query().Add("from", from).Add("to", to).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<MaterialRecostDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<MaterialRecostDetails>($"api/material-recosts/{id}", ct);

    public Task<SaveResult> CreateAsync(MaterialRecostRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/material-recosts", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/material-recosts/{id}", ct);
}
