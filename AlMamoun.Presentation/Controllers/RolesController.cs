using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الأدوار: مجموعات صلاحيات يسمّيها المدير. للمدير وحده.</summary>
[ApiController, AdminOnly]
[Route("api/roles")]
public sealed class RolesController(IRoleService service) : ControllerBase
{
    /// <summary>كل الأدوار.</summary>
    [HttpGet]
    public Task<IReadOnlyList<RoleResponse>> GetAll(CancellationToken ct) => service.GetAllAsync(ct);

    /// <summary>دور واحد ومن أُسند إليهم.</summary>
    [HttpGet("{id:guid}")]
    public Task<RoleDetails> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(RoleRequest request, CancellationToken ct) => service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, RoleRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض ما دام مسنداً إلى أحد.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) => service.DeleteAsync(id, ct);
}
