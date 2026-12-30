using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقارير المواد المطلوبة في الطلبيات.</summary>
public interface IOrderMaterialReportService
{
    /// <summary>المطلوب والمنجز والباقي وما في كل حالة، حسب المادة أو الزبون أو الطلبية أو غيرها.</summary>
    Task<OrderDemandReport> GetDemandAsync(OrderDemandFilter filter, CancellationToken ct = default);

    /// <summary>الموجود من كل مادة بعد الطلبيات المفتوحة، مقابل حدودها.</summary>
    Task<IReadOnlyList<OrderStockRow>> GetStockAsync(OrderStockFilter filter, CancellationToken ct = default);

    /// <summary>ما سيصل، أو سيُسلّم، في كل فترة.</summary>
    Task<OrderArrivalsReport> GetArrivalsAsync(OrderArrivalsFilter filter, CancellationToken ct = default);

    /// <summary>أقلام خطط الشراء بطلبيات بيعها وشرائها.</summary>
    Task<IReadOnlyList<PlannedPurchaseRow>> GetPlannedPurchasesAsync(PlannedPurchasesFilter filter, CancellationToken ct = default);
}
