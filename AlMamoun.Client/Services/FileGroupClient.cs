using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Client.Services;

internal sealed class FileGroupClient(AlMamounConnection api) : IFileGroupService
{
    public Task<IReadOnlyList<FileGroupResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<FileGroupResponse>>("api/file-groups", ct);

    public Task<FileGroupResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<FileGroupResponse>($"api/file-groups/{id}", ct);

    public Task<Guid> CreateAsync(FileGroupRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/file-groups", ct, request);

    public Task UpdateAsync(Guid id, FileGroupRequest request, CancellationToken ct = default) => api.PutAsync($"api/file-groups/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/file-groups/{id}", ct);

    public Task<MergeFilesResult> MergeAsync(Guid id, MergeFilesRequest request, CancellationToken ct = default) =>
        api.PostAsync<MergeFilesResult>($"api/file-groups/{id}/merge", ct, request);
}
