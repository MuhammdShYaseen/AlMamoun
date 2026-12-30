using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>فروق أسعار الصرف على الحسابات الأجنبية.</summary>
public interface IExchangeDifferenceService
{
    Task<IReadOnlyList<ExchangeDifferenceRow>> GetAsync(ExchangeDifferenceFilter filter, CancellationToken ct = default);

    /// <summary>قيد الفروق: الربح على حساب الأرباح والخسارة على حساب الخسائر.</summary>
    Task<SaveResult> CreateEntryAsync(ExchangeDifferenceEntryRequest request, CancellationToken ct = default);
}
