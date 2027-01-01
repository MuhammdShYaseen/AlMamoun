using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>بطاقات الأنماط المقابلة: أي نمط هنا يقابل نمطاً في ملف آخر. تُستعمل في دمج الملفات.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/contra-types")]
public sealed class ContraTypesController(IContraTypeService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ContraTypeCardResponse>> GetAll(CancellationToken ct) => service.GetAllAsync(ct);

    [HttpGet("{id:guid}")]
    public Task<ContraTypeCardResponse> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    [HttpPost]
    public Task<Guid> Create(ContraTypeCardRequest request, CancellationToken ct) => service.CreateAsync(request, ct);

    [HttpPut("{id:guid}")]
    public Task Update(Guid id, ContraTypeCardRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) => service.DeleteAsync(id, ct);
}
