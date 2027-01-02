using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class CustomerStatementClient(AlMamounConnection api) : ICustomerStatementService
{
    public Task<IReadOnlyList<CustomerStatement>> GetAsync(CustomerStatementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CustomerStatement>>("api/customer-statements" + new Query().Add(filter), ct);
}
