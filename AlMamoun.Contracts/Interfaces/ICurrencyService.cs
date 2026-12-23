using AlMamoun.Contracts.DTOs.Currencies;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>العملات وأسعارها.</summary>
public interface ICurrencyService
{
    /// <summary>كل العملات.</summary>
    Task<IReadOnlyList<CurrencyResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(CurrencyRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, CurrencyRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>يسجل سعر العملة من هذا التاريخ فصاعداً.</summary>
    Task AddRateAsync(Guid currencyId, DateTime date, decimal rate, CancellationToken ct = default);
}
