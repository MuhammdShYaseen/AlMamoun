using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Client.Services;

internal sealed class FinancialStatementClient(AlMamounConnection api) : IFinancialStatementService
{
    public Task<IReadOnlyList<StatementLineResponse>> GetLinesAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StatementLineResponse>>("api/financial-statements/lines", ct);

    public Task<IReadOnlyList<StatementSectionResponse>> GetSectionsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StatementSectionResponse>>("api/financial-statements/sections", ct);

    public Task<Guid> CreateSectionAsync(StatementSectionRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/financial-statements/sections", ct, request);

    public Task UpdateSectionAsync(Guid id, StatementSectionRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/financial-statements/sections/{id}", ct, request);

    public Task DeleteSectionAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/financial-statements/sections/{id}", ct);

    public Task<IReadOnlyList<CorrectiveAccountResponse>> GetCorrectiveAccountsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CorrectiveAccountResponse>>("api/financial-statements/corrective-accounts", ct);

    public Task SetCorrectiveAccountsAsync(IReadOnlyList<CorrectiveAccountRequest> requested, CancellationToken ct = default) =>
        api.PutAsync("api/financial-statements/corrective-accounts", ct, requested);

    public Task<IReadOnlyList<UnclassifiedAccount>> GetUnclassifiedAsync(bool withBalanceOnly = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<UnclassifiedAccount>>("api/financial-statements/unclassified-accounts" + new Query()
            .Add("withBalanceOnly", withBalanceOnly), ct);

    public Task<int> ApplyToDescendantsAsync(Guid accountId, CancellationToken ct = default) =>
        api.PostAsync<int>($"api/financial-statements/accounts/{accountId}/apply-to-descendants", ct);
}
