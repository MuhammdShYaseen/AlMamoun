using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>القوائم المالية. تحتاج إلى تصنيف الحسابات من api/financial-statements، وما لم يُصنّف يأتي في missing.</summary>
[ApiController, Screen(PermissionSubject.FinancialReports)]
[Route("api/statement-reports")]
public sealed class StatementReportsController(IStatementReportService service) : ControllerBase
{
    /// <summary>قائمة الدخل عن مدة.</summary>
    [HttpGet("income")]
    public Task<StatementReport> GetIncome([FromQuery] StatementFilter filter, CancellationToken ct) => service.GetIncomeAsync(filter, ct);

    /// <summary>المركز المالي في آخر المدة.</summary>
    [HttpGet("position")]
    public Task<StatementReport> GetPosition([FromQuery] StatementFilter filter, bool withEquity = false, CancellationToken ct = default) =>
        service.GetPositionAsync(filter, withEquity, ct);

    /// <summary>حقوق الملكية في آخر المدة.</summary>
    [HttpGet("equity")]
    public Task<StatementReport> GetEquity([FromQuery] StatementFilter filter, CancellationToken ct) => service.GetEquityAsync(filter, ct);

    /// <summary>التدفقات النقدية عن مدة. كل مبلغ موجب يزيد النقد.</summary>
    [HttpGet("cash-flow")]
    public Task<StatementReport> GetCashFlow([FromQuery] StatementFilter filter, CancellationToken ct) => service.GetCashFlowAsync(filter, ct);

    /// <summary>أرصدة بنود القوائم المالية.</summary>
    [HttpGet("sections")]
    public Task<IReadOnlyList<SectionBalanceRow>> GetSections([FromQuery] StatementFilter filter, Guid? finalAccountId = null, CancellationToken ct = default) =>
        service.GetSectionsAsync(filter, finalAccountId, ct);
}
