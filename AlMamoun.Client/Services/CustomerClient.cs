using AlMamoun.Contracts.DTOs.Customers;

namespace AlMamoun.Client.Services;

internal sealed class CustomerClient(AlMamounConnection api) : ICustomerService
{
    public Task<CustomerDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<CustomerDetails>($"api/customers/{id}", ct);

    public Task<PagedResult<CustomerResponse>> GetListAsync(
        string? search = null, Guid? accountId = null, bool includeHidden = true, Guid? conditionId = null, int page = 1, int pageSize = 100,
        CancellationToken ct = default) =>
        api.GetAsync<PagedResult<CustomerResponse>>("api/customers" + new Query().Add("search", search).Add("accountId", accountId)
            .Add("includeHidden", includeHidden).Add("conditionId", conditionId).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<IReadOnlyList<CustomerPriceResponse>> GetPricesAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CustomerPriceResponse>>($"api/customers/{id}/prices", ct);

    public Task<Guid> CreateAsync(CustomerRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/customers", ct, request);

    public Task UpdateAsync(Guid id, CustomerRequest request, CancellationToken ct = default) => api.PutAsync($"api/customers/{id}", ct, request);

    public Task DeleteAsync(Guid id, bool withAccount = false, CancellationToken ct = default) =>
        api.DeleteAsync($"api/customers/{id}" + new Query().Add("withAccount", withAccount), ct);
}
