using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مجموعات الأنماط في القوائم.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/type-groups")]
public sealed class TypeGroupsController(ITypeGroupService service) : ControllerBase
{
    /// <summary>كل المجموعات مع أنماطها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<TypeGroupResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>مجموعة واحدة مع أنماطها.</summary>
    [HttpGet("{id:guid}")]
    public Task<TypeGroupResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(TypeGroupRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, TypeGroupRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً لتصبح مجموعة رئيسية.</summary>
    [HttpPost("{id:guid}/move")]
    public Task Move(Guid id, Guid newParentId, CancellationToken ct) =>
        service.MoveAsync(id, newParentId, ct);

    /// <summary>حذف المجموعة دون أنماطها. يُرفض إذا كانت تحتها مجموعات.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
