using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class FieldNameClient(AlMamounConnection api) : IFieldNameService
{
    public Task<IReadOnlyList<FieldNameResponse>> GetListAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<FieldNameResponse>>("api/field-names", ct);

    public Task SetAsync(int field, FieldNameRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/field-names/{Query.Escape(field)}", ct, request);

    public Task ResetAsync(int field, CancellationToken ct = default) => api.DeleteAsync($"api/field-names/{Query.Escape(field)}", ct);
}
