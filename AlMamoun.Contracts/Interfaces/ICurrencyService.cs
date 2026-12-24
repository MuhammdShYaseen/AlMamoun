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

    /// <summary>حذف العملة مع سجل أسعارها. يُرفض إذا كانت مستخدمة.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>سجل أسعار العملة، الأحدث أولاً.</summary>
    Task<IReadOnlyList<CurrencyRateResponse>> GetRatesAsync(Guid currencyId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);

    /// <summary>السعر المعتمد في تاريخ معيّن: آخر سعر مسجّل حتى ذلك التاريخ، وإلا فسعر بطاقة العملة.</summary>
    Task<decimal> GetRateAsync(Guid currencyId, DateTime? date = null, CancellationToken ct = default);

    /// <summary>يسجل سعر العملة من هذا التاريخ فصاعداً.</summary>
    /// <param name="overwrite">هل يُستبدل السعر المسجّل في التاريخ نفسه؟ وإلا يُرفض الطلب.</param>
    Task SetRateAsync(Guid currencyId, DateTime date, decimal rate, bool overwrite = false, CancellationToken ct = default);

    /// <summary>حذف سعر من السجل.</summary>
    Task DeleteRateAsync(Guid currencyId, Guid rateId, CancellationToken ct = default);

    /// <summary>يملأ سجل الأسعار من القيود.</summary>
    /// <returns>عدد الأسعار التي أُضيفت أو عُدّلت.</returns>
    Task<int> GenerateRatesAsync(GenerateRatesRequest request, CancellationToken ct = default);
}
