using AlMamoun.Contracts.DTOs.Costing;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقييم المخزون بكل طرق التسعير، وكلفة الإخراج حسب الوارد أولاً صادر أولاً.</summary>
public interface IInventoryCostService
{
    /// <summary>كمية كل مادة وكل أسعارها، وقيمتها بالطريقة المطلوبة.</summary>
    Task<InventoryValuation> GetValuationAsync(InventoryValuationFilter filter, CancellationToken ct = default);

    /// <summary>وسطي شراء المادة في آخر عدد من الأيام، أو قبلها إذا لم يكن فيها شراء.</summary>
    Task<HistoricalCost> GetHistoricalCostAsync(Guid materialId, int days = 30, CancellationToken ct = default);

    /// <summary>كلفة كل قلم خرج في فترة، حسب الوارد أولاً صادر أولاً في مستودعه.</summary>
    Task<IReadOnlyList<StockIssueRow>> GetIssuesAsync(StockIssueFilter filter, CancellationToken ct = default);

    /// <summary>كتابة هذه الكلفة في فواتير الإخراج والمناقلات نفسها، وإعادة توليد قيودها. تُرفض إذا خرجت كمية قبل دخولها.</summary>
    Task<RepriceIssuesResult> RepriceIssuesAsync(RepriceIssuesRequest request, CancellationToken ct = default);
}
