using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class ShortcutClient(AlMamounConnection api) : IShortcutService
{
    public Task<IReadOnlyList<ShortcutResponse>> GetAllAsync(int? type = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ShortcutResponse>>("api/shortcuts" + new Query().Add("type", type), ct);

    public Task<Guid> CreateAsync(ShortcutRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/shortcuts", ct, request);

    public Task UpdateAsync(Guid id, ShortcutRequest request, CancellationToken ct = default) => api.PutAsync($"api/shortcuts/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/shortcuts/{id}", ct);
}
