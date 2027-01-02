using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class OptionClient(AlMamounConnection api) : IOptionService
{
    public Task<FileSettingsResponse> GetSettingsAsync(CancellationToken ct = default) =>
        api.GetAsync<FileSettingsResponse>("api/options/settings", ct);

    public Task UpdateSettingsAsync(FileSettingsRequest request, CancellationToken ct = default) => api.PutAsync("api/options/settings", ct, request);

    public Task<IReadOnlyList<OptionResponse>> GetListAsync(OptionOwner owner, string? prefix = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OptionResponse>>("api/options" + new Query().Add(owner).Add("prefix", prefix), ct);

    public Task<OptionResponse> GetAsync(OptionOwner owner, string name, CancellationToken ct = default) =>
        api.GetAsync<OptionResponse>($"api/options/{Query.Escape(name)}" + new Query().Add(owner), ct);

    public Task SetAsync(OptionOwner owner, IReadOnlyList<OptionRequest> options, CancellationToken ct = default) =>
        api.PutAsync("api/options" + new Query().Add(owner), ct, options);

    public Task<int> DeleteAsync(OptionOwner owner, string name, bool isPrefix = false, CancellationToken ct = default) =>
        api.DeleteAsync<int>($"api/options/{Query.Escape(name)}" + new Query().Add(owner).Add("isPrefix", isPrefix), ct);
}
