using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أعمار الديون. كل دفعة تُعدّ تسديداً لأقدم دين، ولو لم تُربط به.</summary>
public interface IDebtAgeService
{
    /// <summary>الحسابات التي عليها ديون لم تُسدَّد، ورصيد كل منها موزعاً على الفترات.</summary>
    Task<IReadOnlyList<DebtAgeRow>> GetAsync(DebtAgeFilter filter, CancellationToken ct = default);
}
