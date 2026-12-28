using AlMamoun.Contracts.DTOs.Budgets;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>شجرة الفترات: السنوات وما تحتها من فصول وأشهر. تستعملها الموازنات وأهداف المواد وعروض الميزانية.</summary>
public interface IBudgetPeriodService
{
    /// <summary>الشجرة، كل فترة بعد التي فوقها، مرتبة بتاريخ البداية.</summary>
    /// <param name="parentId">فترة وما تحتها. وnull لكل الشجرة.</param>
    /// <param name="leavesOnly">الفترات التي ليس تحتها فترات فقط.</param>
    /// <param name="descending">الأحدث أولاً.</param>
    Task<IReadOnlyList<BudgetPeriodResponse>> GetListAsync(
        Guid? parentId = null, bool leavesOnly = false, bool descending = false, CancellationToken ct = default);

    Task<BudgetPeriodDetails> GetAsync(Guid id, CancellationToken ct = default);

    Task<Guid> CreateAsync(BudgetPeriodRequest request, CancellationToken ct = default);

    Task UpdateAsync(Guid id, BudgetPeriodRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
