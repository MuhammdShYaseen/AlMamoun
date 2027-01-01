using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أعمار البضاعة.</summary>
[ApiController, Screen(PermissionSubject.StockReports)]
[Route("api/stock-reports/ages")]
public sealed class MaterialAgesController(IMaterialAgeService service) : ControllerBase
{
    /// <summary>الموجود من كل مادة موزعاً على فترات حسب تاريخ شرائه.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MaterialAgeRow>> Get([FromQuery] MaterialAgesFilter filter, CancellationToken ct) => service.GetAsync(filter, ct);
}
