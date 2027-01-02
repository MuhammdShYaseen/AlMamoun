using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Client.Services;

internal sealed class AccountClient(AlMamounConnection api) : IAccountService
{
    public Task<AccountDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<AccountDetails>($"api/accounts/{id}", ct);

    public Task<PagedResult<AccountResponse>> GetListAsync(
        string? search = null, Guid? parentId = null, AccountType? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<AccountResponse>>("api/accounts" + new Query().Add("search", search).Add("parentId", parentId).Add("type", type).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<IReadOnlyList<AccountNode>> GetDescendantsAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AccountNode>>($"api/accounts/{id}/descendants", ct);

    public Task<string> GetNextCodeAsync(Guid? parentId = null, CancellationToken ct = default) =>
        api.GetAsync<string>("api/accounts/next-code" + new Query().Add("parentId", parentId), ct);

    public Task<IReadOnlyList<DomainWarning>> CheckLimitAsync(Guid id, decimal debit = 0, decimal credit = 0, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DomainWarning>>($"api/accounts/{id}/limit-check" + new Query().Add("debit", debit).Add("credit", credit), ct);

    public Task<Guid> CreateAsync(AccountRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/accounts", ct, request);

    public Task UpdateAsync(Guid id, AccountRequest request, CancellationToken ct = default) => api.PutAsync($"api/accounts/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/accounts/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/accounts/{id}", ct);
}
