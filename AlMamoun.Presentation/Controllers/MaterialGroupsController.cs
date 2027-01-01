using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مجموعات المواد.</summary>
[ApiController, Screen]
[Route("api/material-groups")]
public sealed class MaterialGroupsController(IMaterialGroupService service) : ControllerBase
{
    /// <summary>كل المجموعات.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MaterialGroupResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>بطاقة مجموعة كاملة.</summary>
    [HttpGet("{id:guid}")]
    public Task<MaterialGroupDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(MaterialGroupRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, MaterialGroupRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً.</summary>
    [HttpPost("{id:guid}/move")]
    public Task Move(Guid id, Guid newParentId, CancellationToken ct) =>
        service.MoveAsync(id, newParentId, ct);

    /// <summary>تعميم حسابات المجموعة على موادها وعلى المجموعات تحتها. تعيد عدد البطاقات المعدّلة.</summary>
    [HttpPost("{id:guid}/apply-accounts")]
    public Task<int> ApplyAccounts(Guid id, bool toMaterials = true, bool toGroups = false, CancellationToken ct = default) =>
        service.ApplyAccountsAsync(id, toMaterials, toGroups, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
