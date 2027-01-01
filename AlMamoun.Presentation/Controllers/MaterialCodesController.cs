using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>رموز قيم خصائص المواد، ومنها يتولد رمز المادة.</summary>
[ApiController, Screen(PermissionSubject.MaterialCodes)]
[Route("api/material-codes")]
public sealed class MaterialCodesController(IMaterialCodeService service) : ControllerBase
{
    /// <summary>الرموز، كلها أو رموز خاصية واحدة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MaterialCodeResponse>> GetList(MaterialCodingField? field = null, CancellationToken ct = default) =>
        service.GetListAsync(field, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(MaterialCodeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, MaterialCodeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. رموز المواد المولّدة سابقاً لا تتغير.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
