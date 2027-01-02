using AlMamoun.Contracts.DTOs.Budgets;

namespace AlMamoun.Client.Services;

internal sealed class AccountBudgetClient(AlMamounConnection api) : IAccountBudgetService
{
    public Task<IReadOnlyList<AccountBudgetSummary>> GetListAsync(
        Guid? accountId = null, Guid? costCenterId = null, Guid? periodId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AccountBudgetSummary>>("api/account-budgets" + new Query().Add("accountId", accountId).Add("costCenterId", costCenterId)
            .Add("periodId", periodId), ct);

    public Task<AccountBudgetDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<AccountBudgetDetails>($"api/account-budgets/{id}", ct);

    public Task<Guid> CreateAsync(AccountBudgetRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/account-budgets", ct, request);

    public Task UpdateAsync(Guid id, AccountBudgetRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/account-budgets/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/account-budgets/{id}", ct);

    public Task<IReadOnlyList<BudgetImportResult>> ImportAsync(BudgetImportRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<BudgetImportResult>>("api/account-budgets/import", ct, request);

    public Task<BudgetCheckResponse> CheckAsync(BudgetCheckRequest request, CancellationToken ct = default) =>
        api.PostAsync<BudgetCheckResponse>("api/account-budgets/check", ct, request);

    public Task<BudgetCheckResponse> CheckBillAsync(Guid billId, bool includePending = false, CancellationToken ct = default) =>
        api.GetAsync<BudgetCheckResponse>($"api/account-budgets/check/bills/{billId}" + new Query().Add("includePending", includePending), ct);

    public Task<BudgetCheckResponse> CheckEntryAsync(Guid entryId, bool includePending = false, CancellationToken ct = default) =>
        api.GetAsync<BudgetCheckResponse>($"api/account-budgets/check/entries/{entryId}" + new Query().Add("includePending", includePending), ct);

    public Task<IReadOnlyList<BudgetCostCenter>> GetCostCenterOrderAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BudgetCostCenter>>("api/account-budgets/cost-centers", ct);

    public Task SetCostCenterOrderAsync(IReadOnlyList<Guid> costCenterIds, CancellationToken ct = default) =>
        api.PutAsync("api/account-budgets/cost-centers", ct, costCenterIds);
}
