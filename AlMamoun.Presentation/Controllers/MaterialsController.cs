using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>المواد.</summary>
[ApiController]
[Route("api/materials")]
public sealed class MaterialsController(IMaterialService service) : ControllerBase
{
    /// <summary>قائمة المواد. البحث في الرمز والاسم والباركود.</summary>
    [HttpGet]
    public Task<PagedResult<MaterialResponse>> GetList(string? search = null, Guid? groupId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, groupId, page, pageSize, ct);

    /// <summary>مادة واحدة مع كميتها وسعرها الوسطي.</summary>
    [HttpGet("{id:guid}")]
    public Task<MaterialResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(MaterialRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, MaterialRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
