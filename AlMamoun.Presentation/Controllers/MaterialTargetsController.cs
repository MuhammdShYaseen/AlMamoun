using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أهداف مبيعات المواد حسب المستودع والفترة.</summary>
[ApiController, Screen(PermissionSubject.MaterialTargets)]
[Route("api/material-targets")]
public sealed class MaterialTargetsController(IMaterialTargetService service) : ControllerBase
{
    /// <summary>الأهداف المحددة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MaterialTargetResponse>> GetList(
        Guid? periodId = null, Guid? storeId = null, Guid? materialId = null, Guid? groupId = null, CancellationToken ct = default) =>
        service.GetListAsync(periodId, storeId, materialId, groupId, ct);

    /// <summary>إضافة أو تعديل الأهداف المرسلة. بقية الأهداف لا تتغير.</summary>
    [HttpPut]
    public Task Set(IReadOnlyList<MaterialTargetRequest> targets, CancellationToken ct) =>
        service.SetAsync(targets, ct);
}
