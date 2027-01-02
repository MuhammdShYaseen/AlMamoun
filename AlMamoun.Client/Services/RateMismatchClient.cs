using AlMamoun.Contracts.DTOs.Currencies;

namespace AlMamoun.Client.Services;

internal sealed class RateMismatchClient(AlMamounConnection api) : IRateMismatchService
{
    public Task<IReadOnlyList<RateMismatch>> GetAsync(RateMismatchFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<RateMismatch>>("api/rate-mismatches" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<RateFixResult>> FixAsync(RateFixRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<RateFixResult>>("api/rate-mismatches/fix", ct, request);
}
