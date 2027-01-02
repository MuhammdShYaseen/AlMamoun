using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class BudgetReportClient(AlMamounConnection api) : IBudgetReportService
{
    public Task<BudgetReport> GetBudgetsAsync(BudgetReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<BudgetReport>("api/budget-reports/budgets" + new Query().Add(filter), ct);

    public Task<AccountLimitsReport> GetLimitsAsync(AccountLimitsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<AccountLimitsReport>("api/budget-reports/limits" + new Query().Add(filter), ct);
}
