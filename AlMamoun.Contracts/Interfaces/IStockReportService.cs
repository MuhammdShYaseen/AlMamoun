using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>جرد المواد وحركتها الإجمالية وحدودها.</summary>
public interface IStockReportService
{
    /// <summary>الجرد المالي حسب أي أبعاد: المواد، والمستودعات، والفئات، وتواريخ الصلاحية، وخصائص المادة.</summary>
    Task<StockInventory> GetInventoryAsync(StockInventoryFilter filter, CancellationToken ct = default);

    /// <summary>مجاميع الإدخال والإخراج حسب أي أبعاد وفترات.</summary>
    Task<StockMovementReport> GetMovementAsync(StockMovementFilter filter, CancellationToken ct = default);

    /// <summary>كميات المواد مقابل حدودها الدنيا والقصوى وحد الطلب، ومتوسط مبيعها.</summary>
    Task<IReadOnlyList<StockLimitsRow>> GetLimitsAsync(StockLimitsFilter filter, CancellationToken ct = default);

    /// <summary>المواد الراكدة.</summary>
    Task<IReadOnlyList<IdleMaterialRow>> GetIdleAsync(IdleMaterialsFilter filter, CancellationToken ct = default);

    /// <summary>
    /// الأقلام التي أنزلت كمية مادة في مستودع تحت الصفر. الكمية تُحسب من أول الملف ومن كل الأنماط، والمدة والأنماط والزبون لما يُعرض وحده.
    /// </summary>
    Task<NegativeStockReport> GetNegativeAsync(StockReportFilter filter, CancellationToken ct = default);

    /// <summary>قيمة المخزون بأسعار البيع المسجّلة، ومطابقتها مع رصيد حساب.</summary>
    Task<StockValueReport> GetValueAsync(StockValueFilter filter, CancellationToken ct = default);
}
