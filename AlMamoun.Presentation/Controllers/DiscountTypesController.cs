using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أنماط الحسم: نسبة أو مبلغ على مجموع الفاتورة، أو شرائح، أو حسم على مواد ومجموعات بعينها.</summary>
[ApiController, Screen(PermissionSubject.DiscountCards)]
[Route("api/discount-types")]
public sealed class DiscountTypesController(IDiscountTypeService service) : ControllerBase
{
    /// <summary>كل الأنماط.</summary>
    [HttpGet]
    public Task<IReadOnlyList<DiscountTypeResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>نمط واحد مع شرائحه وبنوده.</summary>
    [HttpGet("{id:guid}")]
    public Task<DiscountTypeDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(DiscountTypeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, DiscountTypeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>الحسم الذي يعطيه النمط لأقلام فاتورة. لا يحفظ شيئاً.</summary>
    [HttpPost("{id:guid}/calculate"), Screen]
    public Task<DiscountCalculation> Calculate(Guid id, DiscountCalculationRequest request, CancellationToken ct) =>
        service.CalculateAsync(id, request, ct);
}
