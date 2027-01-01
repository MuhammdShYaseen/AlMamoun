using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>خطط الشراء: ما يلزم شراؤه لتغطية طلبيات البيع.</summary>
[ApiController, Screen(PermissionSubject.PurchasePlans)]
[Route("api/purchase-plans")]
public sealed class PurchasePlansController(IPurchasePlanService service) : ControllerBase
{
    /// <summary>أقلام طلبيات البيع التي يمكن وضعها في خطة: مفتوحة، واكتملت موافقاتها، وليست في خطة.</summary>
    [HttpGet("candidates")]
    public Task<IReadOnlyList<PurchaseCandidate>> GetCandidates([FromQuery] PurchaseCandidateFilter filter, CancellationToken ct) =>
        service.GetCandidatesAsync(filter, ct);

    /// <summary>الخطط، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<IReadOnlyList<PurchasePlanSummary>> GetAll([FromQuery] Guid? supplierId, [FromQuery] bool? isOrdered, [FromQuery] Guid? salesOrderId, CancellationToken ct) =>
        service.GetAllAsync(supplierId, isOrdered, salesOrderId, ct);

    [HttpGet("{id:guid}")]
    public Task<PurchasePlanDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة خطة وحساب كمياتها. تعيد معرّفها.</summary>
    [HttpPost]
    public Task<Guid> Create(PurchasePlanRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. يُرفض بعد توليد طلبية الشراء.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, PurchasePlanRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>إعادة حساب كميات الخطة من المتوفر الآن.</summary>
    [HttpPost("{id:guid}/recalculate")]
    public Task Recalculate(Guid id, [FromQuery] bool? perStore, CancellationToken ct) =>
        service.RecalculateAsync(id, perStore ?? false, ct);

    /// <summary>توليد طلبية الشراء من الخطة. حذفها يعيد الخطة قابلة للتعديل.</summary>
    [HttpPost("{id:guid}/order")]
    public Task<SaveResult> GenerateOrder(Guid id, PurchasePlanOrderRequest request, CancellationToken ct) =>
        service.GenerateOrderAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
