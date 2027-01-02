using AlMamoun.Contracts.DTOs.Budgets;

namespace AlMamoun.Client.Services;

internal sealed class BudgetPeriodClient(AlMamounConnection api) : IBudgetPeriodService
{
    public Task<IReadOnlyList<BudgetPeriodResponse>> GetListAsync(
        Guid? parentId = null, bool leavesOnly = false, bool descending = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BudgetPeriodResponse>>("api/budget-periods" + new Query().Add("parentId", parentId).Add("leavesOnly", leavesOnly)
            .Add("descending", descending), ct);

    public Task<BudgetPeriodDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<BudgetPeriodDetails>($"api/budget-periods/{id}", ct);

    public Task<Guid> CreateAsync(BudgetPeriodRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/budget-periods", ct, request);

    public Task UpdateAsync(Guid id, BudgetPeriodRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/budget-periods/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/budget-periods/{id}", ct);
}
