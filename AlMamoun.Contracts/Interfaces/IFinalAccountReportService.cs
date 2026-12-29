using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الحسابات الختامية: المتاجرة، والأرباح والخسائر، والميزانية.</summary>
public interface IFinalAccountReportService
{
    /// <summary>ما يصب في حساب ختامي وفي الختامية التي تحته، ومعه بضاعة آخر المدة.</summary>
    Task<FinalAccountReport> GetAsync(Guid finalAccountId, FinalAccountFilter filter, CancellationToken ct = default);
}
