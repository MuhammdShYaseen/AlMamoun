using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class FavoriteAccountClient(AlMamounConnection api) : IFavoriteAccountService
{
    public Task<IReadOnlyList<FavoriteAccountItem>> GetAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<FavoriteAccountItem>>("api/favorite-accounts", ct);

    public Task SetAsync(IReadOnlyList<FavoriteAccountItem> items, CancellationToken ct = default) =>
        api.PutAsync("api/favorite-accounts", ct, items);
}
