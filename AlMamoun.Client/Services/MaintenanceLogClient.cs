using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Client.Services;

internal sealed class MaintenanceLogClient(AlMamounConnection api) : IMaintenanceLogService
{
    public Task<PagedResult<MaintenanceLogSummary>> GetListAsync(MaintenanceLogFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MaintenanceLogSummary>>("api/maintenance-logs" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<MaintenanceLogDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<MaintenanceLogDetails>($"api/maintenance-logs/{id}", ct);

    public Task<int> DeleteAsync(DateTime before, CancellationToken ct = default) =>
        api.DeleteAsync<int>("api/maintenance-logs" + new Query().Add("before", before), ct);
}
