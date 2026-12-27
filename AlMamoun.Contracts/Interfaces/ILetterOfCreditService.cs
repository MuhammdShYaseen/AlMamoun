using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الاعتمادات المستندية: بنود الكلفة لكل نمط فواتير، وتوزيعها على أقلام الفاتورة.</summary>
public interface ILetterOfCreditService
{
    /// <summary>أنماط الاعتماد مع بنود كلفتها.</summary>
    Task<IReadOnlyList<LetterOfCreditTypeResponse>> GetTypesAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateTypeAsync(LetterOfCreditTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateTypeAsync(Guid id, LetterOfCreditTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف مع بنوده. يُرفض إذا كانت له فواتير.</summary>
    Task DeleteTypeAsync(Guid id, CancellationToken ct = default);

    /// <summary>كلف اعتماد الفاتورة، وحصة كل قلم منها وكلفة وحدته.</summary>
    Task<LetterOfCreditBillDetails> GetBillAsync(Guid billId, CancellationToken ct = default);

    /// <summary>يحفظ كلف الفاتورة ويوزّعها على إضافات أقلامها، ثم يعيد ترحيلها وقيدها كما كانا. القائمة المرسلة تحل محل السابقة كلها.</summary>
    Task<SaveResult> SetBillCostsAsync(Guid billId, IReadOnlyList<LetterOfCreditCostInput> costs, CancellationToken ct = default);

    /// <summary>يلغي كلف الفاتورة وربطها بالاعتماد، ولا يحذف الفاتورة.</summary>
    Task<SaveResult> RemoveBillCostsAsync(Guid billId, CancellationToken ct = default);
}
