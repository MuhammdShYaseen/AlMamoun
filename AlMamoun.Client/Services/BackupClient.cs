using AlMamoun.Contracts.DTOs.DatabaseBackup;

namespace AlMamoun.Client.Services;

internal sealed class BackupClient(AlMamounConnection api) : IBackupService
{
    public Task<IReadOnlyList<BackupInfo>> GetListAsync(CancellationToken ct = default) => api.GetAsync<IReadOnlyList<BackupInfo>>("api/backups", ct);

    public Task<BackupInfo> CreateAsync(BackupRequest request, CancellationToken ct = default) =>
        api.PostAsync<BackupInfo>("api/backups", ct, request);

    public Task<BackupInfo> ImportAsync(string fileName, Stream content, CancellationToken ct = default) =>
        api.UploadAsync<BackupInfo>(HttpMethod.Post, "api/backups/import", ct, content, fileName);

    public Task<RestoreResult> RestoreAsync(string fileName, RestoreRequest request, CancellationToken ct = default) =>
        api.PostAsync<RestoreResult>($"api/backups/{Query.Escape(fileName)}/restore", ct, request);

    public async Task<Stream> DownloadAsync(string fileName, CancellationToken ct = default) =>
        (await api.DownloadAsync(HttpMethod.Get, $"api/backups/{Query.Escape(fileName)}/download", ct).ConfigureAwait(false)).Content;

    public Task DeleteAsync(string fileName, CancellationToken ct = default) => api.DeleteAsync($"api/backups/{Query.Escape(fileName)}", ct);

    public async Task<Stream> GetDataScriptAsync(CancellationToken ct = default) =>
        (await api.DownloadAsync(HttpMethod.Get, "api/backups/data-script", ct).ConfigureAwait(false)).Content;
}
