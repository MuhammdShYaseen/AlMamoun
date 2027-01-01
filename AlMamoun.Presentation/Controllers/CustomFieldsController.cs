using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تعريف الحقول الإضافية. قيمها تُقرأ وتُحفظ مع البطاقة أو المستند في الحقل customFields.</summary>
[ApiController, Screen(PermissionSubject.CustomFields)]
[Route("api/custom-fields")]
public sealed class CustomFieldsController(ICustomFieldService service) : ControllerBase
{
    /// <summary>كل المجموعات مع حقولها، أو المجموعة المرتبطة ببطاقة معينة فقط.</summary>
    [HttpGet("groups")]
    public Task<IReadOnlyList<CustomFieldGroupResponse>> GetGroups(CustomFieldTarget? target = null, CancellationToken ct = default) =>
        service.GetGroupsAsync(target, ct);

    /// <summary>مجموعة واحدة مع حقولها.</summary>
    [HttpGet("groups/{id:guid}")]
    public Task<CustomFieldGroupResponse> GetGroup(Guid id, CancellationToken ct) =>
        service.GetGroupAsync(id, ct);

    /// <summary>إضافة مجموعة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("groups")]
    public Task<Guid> CreateGroup(CustomFieldGroupRequest request, CancellationToken ct) =>
        service.CreateGroupAsync(request, ct);

    /// <summary>تعديل مجموعة أو ربطها أو ترتيب حقولها: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("groups/{id:guid}")]
    public Task UpdateGroup(Guid id, CustomFieldGroupRequest request, CancellationToken ct) =>
        service.UpdateGroupAsync(id, request, ct);

    /// <summary>حذف مجموعة مع حقولها. يلزم withValues=true إذا كانت فيها قيم محفوظة، لأنها تُحذف معها.</summary>
    [HttpDelete("groups/{id:guid}")]
    public Task DeleteGroup(Guid id, bool withValues = false, CancellationToken ct = default) =>
        service.DeleteGroupAsync(id, withValues, ct);

    /// <summary>إضافة حقل إلى مجموعة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("groups/{groupId:guid}/fields")]
    public Task<Guid> AddField(Guid groupId, CustomFieldRequest request, CancellationToken ct) =>
        service.AddFieldAsync(groupId, request, ct);

    /// <summary>تعديل حقل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("fields/{id:guid}")]
    public Task UpdateField(Guid id, CustomFieldRequest request, CancellationToken ct) =>
        service.UpdateFieldAsync(id, request, ct);

    /// <summary>حذف حقل. يلزم withValues=true إذا كانت فيه قيم محفوظة، لأنها تُحذف معه.</summary>
    [HttpDelete("fields/{id:guid}")]
    public Task DeleteField(Guid id, bool withValues = false, CancellationToken ct = default) =>
        service.DeleteFieldAsync(id, withValues, ct);
}
