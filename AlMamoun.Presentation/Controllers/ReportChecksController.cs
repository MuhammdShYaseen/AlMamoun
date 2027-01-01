using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>علامات المراجعة على أسطر التقارير.</summary>
[ApiController, Screen(PermissionSubject.ReviewMarks)]
[Route("api/report-checks")]
public sealed class ReportChecksController(IReportCheckService service) : ControllerBase
{
    /// <summary>ما رُوجع، ومن راجعه ومتى.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ReportCheckResponse>> GetList([FromQuery] ReportCheckFilter filter, CancellationToken ct) => service.GetListAsync(filter, ct);

    /// <summary>وضع العلامة على أسطر أو إزالتها.</summary>
    [HttpPut]
    public Task Set(ReportCheckRequest request, CancellationToken ct) => service.SetAsync(request, ct);
}
