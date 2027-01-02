using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Client.Services;

internal sealed class DataCheckClient(AlMamounConnection api) : IDataCheckService
{
    public Task<IReadOnlyList<DataCheckResponse>> GetListAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DataCheckResponse>>("api/data-checks", ct);

    public Task<IReadOnlyList<DataCheckResult>> RunAsync(IReadOnlyCollection<DataCheck>? checks = null, int top = 100, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DataCheckResult>>("api/data-checks/run" + new Query().Add("checks", checks).Add("top", top), ct);

    public Task<IReadOnlyList<DataFixResult>> FixAsync(DataFixRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<DataFixResult>>("api/data-checks/fix", ct, request);
}
