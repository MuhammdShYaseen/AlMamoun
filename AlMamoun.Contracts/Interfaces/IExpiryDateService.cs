using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تواريخ صلاحية المواد.</summary>
public interface IExpiryDateService
{
    /// <summary>التواريخ الموجودة في مستودع من الأقرب انتهاءً، وما يؤخذ من كل منها لإخراج كمية.</summary>
    Task<IReadOnlyList<ExpirySuggestion>> SuggestAsync(Guid materialId, Guid storeId, decimal? quantity = null, DateTime? date = null, bool includeExpired = false, CancellationToken ct = default);

    /// <summary>الباقي من كل تاريخ أو من كل فاتورة إدخال، مع الأيام الباقية.</summary>
    Task<IReadOnlyList<ExpiryRow>> GetListAsync(ExpiryFilter filter, CancellationToken ct = default);

    /// <summary>المنتهي وما يقترب انتهاؤه. المدة من خيار المستخدم إذا لم تُرسل، وإلا فهي 15 يوماً.</summary>
    Task<IReadOnlyList<ExpiryRow>> GetAlertsAsync(int? days = null, CancellationToken ct = default);

    /// <summary>الكميات التي تنتهي في كل يوم أو شهر أو سنة.</summary>
    Task<IReadOnlyList<ExpiryPeriodRow>> GetByPeriodAsync(ExpiryFilter filter, ExpiryPeriod period = ExpiryPeriod.Month, CancellationToken ct = default);

    /// <summary>كتابة التاريخ في أقلام الإخراج التي بلا تاريخ، من الأقرب انتهاءً، مع تقسيم القلم إذا لزم.</summary>
    Task<AssignExpiryResult> AssignMissingAsync(AssignExpiryRequest request, CancellationToken ct = default);
}
