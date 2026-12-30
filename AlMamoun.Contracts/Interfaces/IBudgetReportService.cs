using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقارير الموازنات التقديرية والسقوف.</summary>
public interface IBudgetReportService
{
    /// <summary>كل موازنة وما نُفّذ منها وما بقي، والحركات التي لا موازنة لها.</summary>
    Task<BudgetReport> GetBudgetsAsync(BudgetReportFilter filter, CancellationToken ct = default);

    /// <summary>أرصدة الحسابات مقابل سقوفها.</summary>
    Task<AccountLimitsReport> GetLimitsAsync(AccountLimitsFilter filter, CancellationToken ct = default);
}
