using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>بطاقات المواد البديلة.</summary>
[ApiController, Screen(PermissionSubject.AlternativeMaterials)]
[Route("api/alternative-materials")]
public sealed class AlternativeMaterialsController(IAlternativeMaterialService service) : ControllerBase
{
    /// <summary>كل البطاقات.</summary>
    [HttpGet]
    public Task<IReadOnlyList<AlternativeMaterialsResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>بطاقة واحدة مع موادها.</summary>
    [HttpGet("{id:guid}")]
    public Task<AlternativeMaterialsDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>بدائل مادة.</summary>
    [HttpGet("of-material/{materialId:guid}")]
    public Task<IReadOnlyList<AlternativeMaterialResponse>> GetAlternatives(Guid materialId, CancellationToken ct) =>
        service.GetAlternativesAsync(materialId, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(AlternativeMaterialsRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, AlternativeMaterialsRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف البطاقة. المواد نفسها لا تتأثر.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
