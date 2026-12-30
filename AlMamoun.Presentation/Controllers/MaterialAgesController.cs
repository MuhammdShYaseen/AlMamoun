using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أعمار البضاعة.</summary>
[ApiController]
[Route("api/stock-reports/ages")]
public sealed class MaterialAgesController(IMaterialAgeService service) : ControllerBase
{
    /// <summary>الموجود من كل مادة موزعاً على فترات حسب تاريخ شرائه.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MaterialAgeRow>> Get([FromQuery] MaterialAgesFilter filter, CancellationToken ct) => service.GetAsync(filter, ct);
}
