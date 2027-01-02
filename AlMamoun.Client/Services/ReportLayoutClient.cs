using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class ReportLayoutClient(AlMamounConnection api) : IReportLayoutService
{
    public Task<IReadOnlyList<ReportLayoutResponse>> GetListAsync(int? reportId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ReportLayoutResponse>>("api/report-layouts" + new Query().Add("reportId", reportId), ct);

    public Task<ReportLayoutDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<ReportLayoutDetails>($"api/report-layouts/{id}", ct);

    public Task<Guid> CreateAsync(ReportLayoutRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/report-layouts", ct, request);

    public Task UpdateAsync(Guid id, ReportLayoutRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/report-layouts/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/report-layouts/{id}", ct);

    public Task<ReportStateResponse> GetStateAsync(int reportId, Guid? sourceId = null, CancellationToken ct = default) =>
        api.GetAsync<ReportStateResponse>($"api/report-layouts/states/{Query.Escape(reportId)}" + new Query().Add("sourceId", sourceId), ct);

    public Task SaveStateAsync(int reportId, ReportStateRequest request, Guid? sourceId = null, CancellationToken ct = default) =>
        api.PutAsync($"api/report-layouts/states/{Query.Escape(reportId)}" + new Query().Add("sourceId", sourceId), ct, request);

    public Task ClearStateAsync(int reportId, Guid? sourceId = null, CancellationToken ct = default) =>
        api.DeleteAsync($"api/report-layouts/states/{Query.Escape(reportId)}" + new Query().Add("sourceId", sourceId), ct);

    public Task<IReadOnlyList<BillTypeOrderResponse>> GetBillTypeOrderAsync(string reportName, string category = "", CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BillTypeOrderResponse>>("api/report-layouts/bill-type-order" + new Query().Add("reportName", reportName)
            .Add("category", category), ct);

    public Task SetBillTypeOrderAsync(string reportName, IReadOnlyList<Guid> billTypeIds, string category = "", CancellationToken ct = default) =>
        api.PutAsync("api/report-layouts/bill-type-order" + new Query().Add("reportName", reportName).Add("category", category), ct, billTypeIds);
}
