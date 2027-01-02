using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Client.Services;

internal sealed class MaintenanceClient(AlMamounConnection api) : IMaintenanceService
{
    public Task<BalanceCheck> CheckBalancesAsync(CancellationToken ct = default) => api.GetAsync<BalanceCheck>("api/maintenance/balances", ct);

    public Task<BalanceCheck> RebuildBalancesAsync(CancellationToken ct = default) =>
        api.PostAsync<BalanceCheck>("api/maintenance/balances/rebuild", ct);

    public Task<RenumberResult> RenumberAsync(RenumberRequest request, CancellationToken ct = default) =>
        api.PostAsync<RenumberResult>("api/maintenance/renumber", ct, request);

    public Task<IReadOnlyList<MissingNumbers>> GetMissingNumbersAsync(IReadOnlyCollection<Guid>? typeIds = null, int from = 1, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MissingNumbers>>("api/maintenance/missing-numbers" + new Query().Add("typeIds", typeIds).Add("from", from), ct);

    public Task<int> AssignContraAccountsAsync(CancellationToken ct = default) => api.PostAsync<int>("api/maintenance/contra-accounts", ct);
}
