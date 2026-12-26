using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط الحسم: نسبة أو مبلغ على مجموع الفاتورة، أو شرائح، أو حسم على مواد ومجموعات بعينها.</summary>
public interface IDiscountTypeService
{
    /// <summary>كل الأنماط.</summary>
    Task<IReadOnlyList<DiscountTypeResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>نمط واحد مع شرائحه وبنوده.</summary>
    Task<DiscountTypeDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(DiscountTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, DiscountTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>الحسم الذي يعطيه النمط لأقلام فاتورة. لا يحفظ شيئاً.</summary>
    Task<DiscountCalculation> CalculateAsync(Guid id, DiscountCalculationRequest request, CancellationToken ct = default);
}
