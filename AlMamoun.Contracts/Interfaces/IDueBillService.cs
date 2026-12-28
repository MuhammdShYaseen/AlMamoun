using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>استحقاق الفواتير الآجلة وتنبيهاتها.</summary>
public interface IDueBillService
{
    /// <summary>الفواتير الآجلة واستحقاقاتها وما بقي منها، الأقرب استحقاقاً أولاً.</summary>
    Task<IReadOnlyList<DueBillRow>> GetListAsync(DueBillFilter filter, CancellationToken ct = default);

    /// <summary>مجاميع القائمة نفسها حسب الزبون أو التاريخ أو مركز الكلفة أو المندوب أو البائع.</summary>
    Task<IReadOnlyList<DueBillGroup>> GetSummaryAsync(DueBillFilter filter, DueBillGrouping groupBy, CancellationToken ct = default);

    /// <summary>الفواتير التي حل موعد التنبيه إليها، من الأنماط المفعّل تنبيهها.</summary>
    Task<IReadOnlyList<DueBillRow>> GetAlertsAsync(CancellationToken ct = default);

    /// <summary>إعداد التنبيه للأنماط التي تستعمل شروط الدفع.</summary>
    /// <param name="ofOrders">أنماط الطلبيات بدل أنماط الفواتير.</param>
    Task<IReadOnlyList<DueAlertResponse>> GetAlertSettingsAsync(bool ofOrders = false, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task SetAlertAsync(Guid billTypeId, DueAlertRequest request, CancellationToken ct = default);

    /// <summary>إضافة استحقاق افتتاحي مع قيده. تعيد معرّف القيد ورقمه.</summary>
    Task<SaveResult> CreateOpeningAsync(OpeningDueRequest request, CancellationToken ct = default);

    /// <summary>استبدال استحقاق افتتاحي وقيده. رقم القيد ودفعاته تبقى، ومعرّفه يتغير.</summary>
    Task<SaveResult> UpdateOpeningAsync(Guid id, OpeningDueRequest request, CancellationToken ct = default);

    /// <summary>حذف استحقاق افتتاحي مع قيده.</summary>
    Task DeleteOpeningAsync(Guid id, CancellationToken ct = default);
}
