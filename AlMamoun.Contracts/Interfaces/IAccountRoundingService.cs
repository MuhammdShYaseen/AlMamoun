using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقريب الأرصدة وتصفير الصغير منها.</summary>
public interface IAccountRoundingService
{
    /// <summary>الأرصدة التي تتغير، وفرق كل منها. لا يسجّل شيئاً.</summary>
    Task<IReadOnlyList<AccountRoundingRow>> PreviewAsync(AccountRoundingFilter filter, CancellationToken ct = default);

    /// <summary>يسجّل الفروق في قيد واحد.</summary>
    Task<SaveResult> CreateEntryAsync(RoundingEntryRequest request, CancellationToken ct = default);
}
