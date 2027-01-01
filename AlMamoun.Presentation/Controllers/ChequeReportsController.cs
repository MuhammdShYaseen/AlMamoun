using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير الأوراق المالية.</summary>
[ApiController, Screen(PermissionSubject.ChequeReports)]
[Route("api/cheque-reports")]
public sealed class ChequeReportsController(IChequeReportService service) : ControllerBase
{
    /// <summary>الأوراق بكل شروطها، ومجاميعها مع groupBy.</summary>
    [HttpGet("papers")]
    public Task<ChequePapersReport> GetPapers([FromQuery] ChequePapersFilter filter, CancellationToken ct) => service.GetPapersAsync(filter, ct);

    /// <summary>استحقاق الأوراق التي لم تنته على فترات.</summary>
    [HttpGet("dues")]
    public Task<ChequeDuesReport> GetDues([FromQuery] ChequeDuesFilter filter, CancellationToken ct) => service.GetDuesAsync(filter, ct);

    /// <summary>حركة الأوراق: العمليات التي جرت عليها في مدة.</summary>
    [HttpGet("moves")]
    public Task<ChequeMovesReport> GetMoves([FromQuery] ChequeMovesFilter filter, CancellationToken ct) => service.GetMovesAsync(filter, ct);

    /// <summary>مطابقة الأوراق مع أرصدة حسابات المحافظ حتى يوم.</summary>
    [HttpGet("portfolio-check")]
    public Task<PortfolioCheckReport> CheckPortfolios(DateTime? date = null, CancellationToken ct = default) => service.CheckPortfoliosAsync(date, ct);

    /// <summary>تنبيه الأوراق المستحقة خلال days يوماً.</summary>
    [HttpGet("accrued")]
    public Task<IReadOnlyList<AccruedChequesRow>> GetAccrued([FromQuery] AccruedChequesFilter filter, CancellationToken ct) => service.GetAccruedAsync(filter, ct);
}
