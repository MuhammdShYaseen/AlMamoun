using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>قوائم من بطاقات المواد.</summary>
[ApiController, Screen(PermissionSubject.StockReports)]
[Route("api/material-lists")]
public sealed class MaterialListReportsController(IMaterialListReportService service) : ControllerBase
{
    /// <summary>شجرة المجموعات وموادها.</summary>
    [HttpGet("tree")]
    public Task<IReadOnlyList<MaterialTreeRow>> GetTree(Guid? groupId = null, bool withMaterials = true, CancellationToken ct = default) =>
        service.GetTreeAsync(groupId, withMaterials, ct);

    /// <summary>المواد المضافة في مدة.</summary>
    [HttpGet("new")]
    public Task<IReadOnlyList<NewMaterialRow>> GetNew(DateTime from, DateTime to, CancellationToken ct) => service.GetNewAsync(from, to, ct);

    /// <summary>المواد المجمّعة ومكوّناتها.</summary>
    [HttpGet("assembled")]
    public Task<IReadOnlyList<AssembledMaterialRow>> GetAssembled(Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default) =>
        service.GetAssembledAsync(materialId, groupId, conditionId, ct);

    /// <summary>المواد البديلة، الأرخص أولاً أو الأكثر كمية.</summary>
    [HttpGet("alternatives")]
    public Task<IReadOnlyList<AlternativeMaterialsRow>> GetAlternatives(Guid? materialId = null, bool byQuantity = false, CancellationToken ct = default) =>
        service.GetAlternativesAsync(materialId, byQuantity, ct);
}
