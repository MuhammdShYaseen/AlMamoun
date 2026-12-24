using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط الأوراق المالية.</summary>
public interface IChequeTypeService
{
    /// <summary>كل الأنماط.</summary>
    Task<IReadOnlyList<ChequeTypeResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة نمط كاملة.</summary>
    Task<ChequeTypeDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(ChequeTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, ChequeTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
