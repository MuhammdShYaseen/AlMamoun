using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الحسابات الختامية: المتاجرة والأرباح والخسائر والميزانية. لا تحتاج إلى تصنيف الحسابات.</summary>
[ApiController, Screen(PermissionSubject.FinancialReports)]
[Route("api/final-accounts")]
public sealed class FinalAccountReportsController(IFinalAccountReportService service) : ControllerBase
{
    /// <summary>ما يصب في حساب ختامي وفي الختامية التي تحته، ومعه بضاعة آخر المدة.</summary>
    [HttpGet("{finalAccountId:guid}")]
    public Task<FinalAccountReport> Get(Guid finalAccountId, [FromQuery] FinalAccountFilter filter, CancellationToken ct) => service.GetAsync(finalAccountId, filter, ct);
}
