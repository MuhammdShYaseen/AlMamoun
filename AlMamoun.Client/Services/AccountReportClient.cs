using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class AccountReportClient(AlMamounConnection api) : IAccountReportService
{
    public Task<AccountBalancesReport> GetBalancesAsync(AccountBalancesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<AccountBalancesReport>("api/account-reports/balances" + new Query().Add(filter), ct);

    public Task<AccountMovementReport> GetMovementAsync(AccountMovementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<AccountMovementReport>("api/account-reports/movement" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<AccountTreeRow>> GetTreeAsync(Guid? accountId = null, Guid? finalAccountId = null, bool usedOnly = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AccountTreeRow>>("api/account-reports/tree" + new Query().Add("accountId", accountId).Add("finalAccountId", finalAccountId)
            .Add("usedOnly", usedOnly), ct);

    public Task<IReadOnlyList<CurrencyBalanceRow>> GetCurrencyBalancesAsync(
        Guid accountId, DateTime? to = null, bool includeUnposted = false, int? salesmanNumber = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CurrencyBalanceRow>>($"api/account-reports/currency-balances/{accountId}" + new Query().Add("to", to)
            .Add("includeUnposted", includeUnposted).Add("salesmanNumber", salesmanNumber), ct);

    public Task<CashMovementReport> GetCashMovementAsync(CashMovementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<CashMovementReport>("api/account-reports/cash-movement" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<FavoriteAccountRow>> GetFavoritesAsync(FavoriteAccountsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<FavoriteAccountRow>>("api/account-reports/favorites" + new Query().Add(filter), ct);
}
