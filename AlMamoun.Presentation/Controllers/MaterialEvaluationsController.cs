using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقييم عينات المواد من الموردين.</summary>
[ApiController, Screen(PermissionSubject.Evaluations)]
[Route("api/material-evaluations")]
public sealed class MaterialEvaluationsController(IMaterialEvaluationService service) : ControllerBase
{
    /// <summary>التقييمات واختباراتها، الأحدث أولاً. مع شروط الاختبار تظهر الاختبارات المطابقة وحدها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<MaterialEvaluationResponse>> GetList([FromQuery] MaterialEvaluationFilter filter, CancellationToken ct) =>
        service.GetListAsync(filter, ct);

    [HttpGet("{id:guid}")]
    public Task<MaterialEvaluationResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    [HttpPost]
    public Task<Guid> Create(MaterialEvaluationRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, MaterialEvaluationRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
