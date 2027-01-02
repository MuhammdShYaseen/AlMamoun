using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أسماء الحقول التي غيّرها المستخدم، مثل أسماء الأسعار والحقول الحرة.</summary>
[ApiController, Screen]
[Route("api/field-names")]
public sealed class FieldNamesController(IFieldNameService service) : ControllerBase
{
    /// <summary>الأسماء التي غيّرها المستخدم. ما ليس فيها يبقى باسمه الأصلي.</summary>
    [HttpGet]
    public Task<IReadOnlyList<FieldNameResponse>> GetList(CancellationToken ct) =>
        service.GetListAsync(ct);

    /// <summary>تغيير اسم حقل.</summary>
    [HttpPut("{field:int}"), Screen(PermissionSubject.Settings, PermissionOperation.Modify)]
    public Task Set(int field, FieldNameRequest request, CancellationToken ct) =>
        service.SetAsync(field, request, ct);

    /// <summary>إعادة الحقل إلى اسمه الأصلي.</summary>
    [HttpDelete("{field:int}"), Screen(PermissionSubject.Settings, PermissionOperation.Delete)]
    public Task Reset(int field, CancellationToken ct) =>
        service.ResetAsync(field, ct);
}
