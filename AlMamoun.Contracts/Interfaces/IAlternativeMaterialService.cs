using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بطاقات المواد البديلة: مواد يحل بعضها محل بعض في التصنيع والبيع.</summary>
public interface IAlternativeMaterialService
{
    /// <summary>كل البطاقات.</summary>
    Task<IReadOnlyList<AlternativeMaterialsResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة واحدة مع موادها.</summary>
    Task<AlternativeMaterialsDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>بدائل مادة. القائمة فارغة إذا لم تكن في أي بطاقة.</summary>
    Task<IReadOnlyList<AlternativeMaterialResponse>> GetAlternativesAsync(Guid materialId, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(AlternativeMaterialsRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, AlternativeMaterialsRequest request, CancellationToken ct = default);

    /// <summary>حذف البطاقة. المواد نفسها لا تتأثر.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
