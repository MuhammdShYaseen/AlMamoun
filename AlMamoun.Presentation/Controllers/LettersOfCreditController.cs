using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الاعتمادات المستندية: بنود الكلفة لكل نمط فواتير، وتوزيعها على أقلام الفاتورة.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/letters-of-credit")]
public sealed class LettersOfCreditController(ILetterOfCreditService service) : ControllerBase
{
    /// <summary>أنماط الاعتماد مع بنود كلفتها.</summary>
    [HttpGet("types")]
    public Task<IReadOnlyList<LetterOfCreditTypeResponse>> GetTypes(CancellationToken ct) =>
        service.GetTypesAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("types")]
    public Task<Guid> CreateType(LetterOfCreditTypeRequest request, CancellationToken ct) =>
        service.CreateTypeAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("types/{id:guid}")]
    public Task UpdateType(Guid id, LetterOfCreditTypeRequest request, CancellationToken ct) =>
        service.UpdateTypeAsync(id, request, ct);

    /// <summary>حذف مع بنوده. يُرفض إذا كانت له فواتير.</summary>
    [HttpDelete("types/{id:guid}")]
    public Task DeleteType(Guid id, CancellationToken ct) =>
        service.DeleteTypeAsync(id, ct);

    /// <summary>كلف اعتماد الفاتورة، وحصة كل قلم منها وكلفة وحدته.</summary>
    [HttpGet("bills/{billId:guid}")]
    public Task<LetterOfCreditBillDetails> GetBill(Guid billId, CancellationToken ct) =>
        service.GetBillAsync(billId, ct);

    /// <summary>يحفظ كلف الفاتورة ويوزّعها على إضافات أقلامها، ثم يعيد ترحيلها وقيدها كما كانا. القائمة المرسلة تحل محل السابقة كلها.</summary>
    [HttpPut("bills/{billId:guid}"), Screen]
    public Task<SaveResult> SetBillCosts(Guid billId, IReadOnlyList<LetterOfCreditCostInput> costs, CancellationToken ct) =>
        service.SetBillCostsAsync(billId, costs, ct);

    /// <summary>يلغي كلف الفاتورة وربطها بالاعتماد، ولا يحذف الفاتورة.</summary>
    [HttpDelete("bills/{billId:guid}"), Screen]
    public Task<SaveResult> RemoveBillCosts(Guid billId, CancellationToken ct) =>
        service.RemoveBillCostsAsync(billId, ct);
}
