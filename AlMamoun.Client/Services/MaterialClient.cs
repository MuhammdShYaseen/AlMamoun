using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Client.Services;

internal sealed class MaterialClient(AlMamounConnection api) : IMaterialService
{
    public Task<MaterialDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<MaterialDetails>($"api/materials/{id}", ct);

    public Task<PagedResult<MaterialResponse>> GetListAsync(
        MaterialFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MaterialResponse>>("api/materials" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<IReadOnlyList<MaterialMatch>> FindAsync(string value, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialMatch>>("api/materials/find" + new Query().Add("value", value), ct);

    public Task<Guid> CreateAsync(MaterialRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/materials", ct, request);

    public Task UpdateAsync(Guid id, MaterialRequest request, CancellationToken ct = default) => api.PutAsync($"api/materials/{id}", ct, request);

    public Task<MaterialBulkResult> UpdateManyAsync(MaterialBulkRequest request, CancellationToken ct = default) =>
        api.PutAsync<MaterialBulkResult>("api/materials/bulk", ct, request);

    public Task CopyAccountsAsync(Guid id, Guid sourceId, CancellationToken ct = default) =>
        api.PostAsync($"api/materials/{id}/copy-accounts" + new Query().Add("sourceId", sourceId), ct);

    public Task<int> ReplaceAccountAsync(Guid accountId, Guid newAccountId, CancellationToken ct = default) =>
        api.PostAsync<int>("api/materials/replace-account" + new Query().Add("accountId", accountId).Add("newAccountId", newAccountId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/materials/{id}", ct);
}
