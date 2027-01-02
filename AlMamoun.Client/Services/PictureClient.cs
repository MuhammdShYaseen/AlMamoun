using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class PictureClient(AlMamounConnection api) : IPictureService
{
    public Task<PagedResult<PictureResponse>> GetListAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<PictureResponse>>("api/pictures" + new Query().Add("search", search).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<PictureResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<PictureResponse>($"api/pictures/{id}", ct);

    public async Task<PictureFile> GetContentAsync(Guid id, CancellationToken ct = default)
    {
        var (fileName, content) = await api.DownloadAsync(HttpMethod.Get, $"api/pictures/{id}/content", ct).ConfigureAwait(false);
        return new PictureFile(fileName, content);
    }

    public Task<PictureResponse> CreateAsync(string fileName, Stream content, CancellationToken ct = default) =>
        api.UploadAsync<PictureResponse>(HttpMethod.Post, "api/pictures", ct, content, fileName);

    public Task<PictureResponse> ReplaceAsync(Guid id, string fileName, Stream content, CancellationToken ct = default) =>
        api.UploadAsync<PictureResponse>(HttpMethod.Put, $"api/pictures/{id}/content", ct, content, fileName);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/pictures/{id}", ct);
}
