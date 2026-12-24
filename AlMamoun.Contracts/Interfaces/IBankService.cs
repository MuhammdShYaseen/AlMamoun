using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>المصارف التي تصدر عنها الأوراق المالية أو تُرسل إليها.</summary>
public interface IBankService
{
    /// <summary>كل المصارف.</summary>
    Task<IReadOnlyList<BankResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة واحدة.</summary>
    Task<BankResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(BankRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, BankRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
