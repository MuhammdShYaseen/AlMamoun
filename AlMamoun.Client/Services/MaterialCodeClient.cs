using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Client.Services;

internal sealed class MaterialCodeClient(AlMamounConnection api) : IMaterialCodeService
{
    public Task<IReadOnlyList<MaterialCodeResponse>> GetListAsync(MaterialCodingField? field = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialCodeResponse>>("api/material-codes" + new Query().Add("field", field), ct);

    public Task<Guid> CreateAsync(MaterialCodeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/material-codes", ct, request);

    public Task UpdateAsync(Guid id, MaterialCodeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/material-codes/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/material-codes/{id}", ct);
}
