using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقييم الموردين ومعاييره.</summary>
[ApiController, Screen(PermissionSubject.Evaluations)]
[Route("api/supplier-evaluations")]
public sealed class SupplierEvaluationsController(ISupplierEvaluationService service) : ControllerBase
{
    /// <summary>معايير التقييم.</summary>
    [HttpGet("criteria")]
    public Task<IReadOnlyList<EvaluationCriterionResponse>> GetCriteria(CancellationToken ct) =>
        service.GetCriteriaAsync(ct);

    [HttpPost("criteria")]
    public Task<Guid> CreateCriterion(EvaluationCriterionRequest request, CancellationToken ct) =>
        service.CreateCriterionAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("criteria/{id:guid}")]
    public Task UpdateCriterion(Guid id, EvaluationCriterionRequest request, CancellationToken ct) =>
        service.UpdateCriterionAsync(id, request, ct);

    /// <summary>يُرفض إذا استُعمل في تقييم.</summary>
    [HttpDelete("criteria/{id:guid}")]
    public Task DeleteCriterion(Guid id, CancellationToken ct) =>
        service.DeleteCriterionAsync(id, ct);

    /// <summary>التقييمات مع درجاتها ومتوسطها المرجّح، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<IReadOnlyList<SupplierEvaluationResponse>> GetList([FromQuery] SupplierEvaluationFilter filter, CancellationToken ct) =>
        service.GetListAsync(filter, ct);

    [HttpGet("{id:guid}")]
    public Task<SupplierEvaluationResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    [HttpPost]
    public Task<Guid> Create(SupplierEvaluationRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, SupplierEvaluationRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
