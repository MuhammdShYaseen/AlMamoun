using AlMamoun.Contracts.DTOs.Costing;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الوسطي المرجح الثابت: سعر واحد للمادة في كل شهر.</summary>
public interface IPeriodAverageService
{
    /// <summary>الأسعار المحسوبة لكل مادة في كل فترة.</summary>
    Task<IReadOnlyList<PeriodAverageRow>> GetListAsync(DateTime? from = null, DateTime? to = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default);

    /// <summary>الأسعار التي تخالف الفواتير في الأشهر من from إلى to. سببها فاتورة تغيّرت بعد الحساب، ويصححها CalculateAsync.</summary>
    Task<IReadOnlyList<PeriodAverageDifference>> CheckAsync(PeriodAverageRequest request, CancellationToken ct = default);

    /// <summary>حساب الأسعار لفترات متتالية، وحذف الفترات التي بعدها للمواد نفسها. يعيد عدد الأسعار.</summary>
    Task<int> CalculateAsync(PeriodAverageRequest request, CancellationToken ct = default);
}
