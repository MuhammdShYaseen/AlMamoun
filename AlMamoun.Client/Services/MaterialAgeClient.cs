using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class MaterialAgeClient(AlMamounConnection api) : IMaterialAgeService
{
    public Task<IReadOnlyList<MaterialAgeRow>> GetAsync(MaterialAgesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialAgeRow>>("api/stock-reports/ages" + new Query().Add(filter), ct);
}
