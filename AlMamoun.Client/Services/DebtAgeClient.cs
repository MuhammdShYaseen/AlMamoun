using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Client.Services;

internal sealed class DebtAgeClient(AlMamounConnection api) : IDebtAgeService
{
    public Task<IReadOnlyList<DebtAgeRow>> GetAsync(DebtAgeFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DebtAgeRow>>("api/debt-ages" + new Query().Add(filter), ct);
}
