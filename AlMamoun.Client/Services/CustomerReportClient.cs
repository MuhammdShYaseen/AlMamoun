using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class CustomerReportClient(AlMamounConnection api) : ICustomerReportService
{
    public Task<CustomerBalancesReport> GetBalancesAsync(CustomerBalancesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<CustomerBalancesReport>("api/customer-reports/balances" + new Query().Add(filter), ct);

    public Task<CollectionReport> GetCollectionRatesAsync(CollectionRatesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<CollectionReport>("api/customer-reports/collection-rates" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<IdleCustomerRow>> GetIdleAsync(IdleCustomersFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<IdleCustomerRow>>("api/customer-reports/idle" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<NewCustomerRow>> GetNewAsync(NewCustomersFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<NewCustomerRow>>("api/customer-reports/new" + new Query().Add(filter), ct);

    public Task<CustomerActivityReport> GetActivityAsync(CustomerActivityFilter filter, CancellationToken ct = default) =>
        api.GetAsync<CustomerActivityReport>("api/customer-reports/activity" + new Query().Add(filter), ct);

    public Task<CustomerDuesReport> GetDuesAsync(CustomerDuesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<CustomerDuesReport>("api/customer-reports/dues" + new Query().Add(filter), ct);
}
