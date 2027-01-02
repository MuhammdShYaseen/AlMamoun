using AlMamoun.Contracts.DTOs.DatabaseBackup;

namespace AlMamoun.Client.Services;

internal sealed class BackupScheduleClient(AlMamounConnection api) : IBackupScheduleService
{
    public Task<IReadOnlyList<BackupScheduleResponse>> GetListAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BackupScheduleResponse>>("api/backup-schedules", ct);

    public Task<Guid> CreateAsync(BackupScheduleRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/backup-schedules", ct, request);

    public Task UpdateAsync(Guid id, BackupScheduleRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/backup-schedules/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/backup-schedules/{id}", ct);

    public Task<BackupInfo> RunAsync(Guid id, CancellationToken ct = default) => api.PostAsync<BackupInfo>($"api/backup-schedules/{id}/run", ct);
}
