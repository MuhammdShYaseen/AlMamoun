using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class ReportCheckClient(AlMamounConnection api) : IReportCheckService
{
    public Task<IReadOnlyList<ReportCheckResponse>> GetListAsync(ReportCheckFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ReportCheckResponse>>("api/report-checks" + new Query().Add(filter), ct);

    public Task SetAsync(ReportCheckRequest request, CancellationToken ct = default) => api.PutAsync("api/report-checks", ct, request);
}
