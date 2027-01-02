using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class AnalyticalReportClient(AlMamounConnection api) : IAnalyticalReportService
{
    public Task<IReadOnlyList<AnalyticalReportGroupResponse>> GetGroupsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AnalyticalReportGroupResponse>>("api/analytical-reports/groups", ct);

    public Task<Guid> CreateGroupAsync(AnalyticalReportGroupRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/analytical-reports/groups", ct, request);

    public Task UpdateGroupAsync(Guid id, AnalyticalReportGroupRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/analytical-reports/groups/{id}", ct, request);

    public Task DeleteGroupAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/analytical-reports/groups/{id}", ct);

    public Task<AnalyticalReportDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<AnalyticalReportDetails>($"api/analytical-reports/{id}", ct);

    public Task<Guid> CreateAsync(AnalyticalReportRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/analytical-reports", ct, request);

    public Task UpdateAsync(Guid id, AnalyticalReportRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/analytical-reports/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/analytical-reports/{id}", ct);
}
