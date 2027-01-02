using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class CustomReportClient(AlMamounConnection api) : ICustomReportService
{
    public Task<IReadOnlyList<CustomReportResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CustomReportResponse>>("api/custom-reports", ct);

    public Task<CustomReportDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<CustomReportDetails>($"api/custom-reports/{id}", ct);

    public Task<Guid> CreateAsync(CustomReportRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/custom-reports", ct, request);

    public Task UpdateAsync(Guid id, CustomReportRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/custom-reports/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/custom-reports/{id}", ct);
}
