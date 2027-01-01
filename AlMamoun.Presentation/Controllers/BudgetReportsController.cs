using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير الموازنات والسقوف.</summary>
[ApiController, Screen(PermissionSubject.Budgets)]
[Route("api/budget-reports")]
public sealed class BudgetReportsController(IBudgetReportService service) : ControllerBase
{
    /// <summary>الموازنات مقابل الحركة.</summary>
    [HttpGet("budgets")]
    public Task<BudgetReport> GetBudgets([FromQuery] BudgetReportFilter filter, CancellationToken ct) => service.GetBudgetsAsync(filter, ct);

    /// <summary>أرصدة الحسابات مقابل السقوف في بطاقاتها.</summary>
    [HttpGet("limits")]
    public Task<AccountLimitsReport> GetLimits([FromQuery] AccountLimitsFilter filter, CancellationToken ct) => service.GetLimitsAsync(filter, ct);
}
