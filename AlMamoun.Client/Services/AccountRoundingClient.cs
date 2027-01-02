using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class AccountRoundingClient(AlMamounConnection api) : IAccountRoundingService
{
    public Task<IReadOnlyList<AccountRoundingRow>> PreviewAsync(AccountRoundingFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AccountRoundingRow>>("api/account-rounding" + new Query().Add(filter), ct);

    public Task<SaveResult> CreateEntryAsync(RoundingEntryRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/account-rounding/entries", ct, request);
}
