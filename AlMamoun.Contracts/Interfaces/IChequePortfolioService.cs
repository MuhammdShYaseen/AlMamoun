using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>محافظ الأوراق المالية وحساباتها.</summary>
public interface IChequePortfolioService
{
    /// <summary>كل المحافظ.</summary>
    Task<IReadOnlyList<ChequePortfolioResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة واحدة.</summary>
    Task<ChequePortfolioResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(ChequePortfolioRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, ChequePortfolioRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
