using AlMamoun.Contracts.DTOs.Branches;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أقسام البيع ومجموعات موادها.</summary>
[ApiController, Screen(PermissionSubject.Departments)]
[Route("api/departments")]
public sealed class DepartmentsController(IDepartmentService service) : ControllerBase
{
    /// <summary>كل الأقسام، أو أقسام فرع واحد.</summary>
    [HttpGet]
    public Task<IReadOnlyList<DepartmentResponse>> GetAll(Guid? branchId = null, CancellationToken ct = default) =>
        service.GetAllAsync(branchId, ct);

    /// <summary>بطاقة قسم واحد مع مجموعات مواده.</summary>
    [HttpGet("{id:guid}")]
    public Task<DepartmentDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(DepartmentRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, DepartmentRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً.</summary>
    [HttpPost("{id:guid}/move")]
    public Task Move(Guid id, Guid newParentId, CancellationToken ct) =>
        service.MoveAsync(id, newParentId, ct);

    /// <summary>حذف. يُرفض إذا كان تحته أقسام أو كان مستعملاً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
