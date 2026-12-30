using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>المبيعات وأرباحها.</summary>
public interface ISalesReportService
{
    /// <summary>فواتير المدة بمبالغها وأرباحها، ومجموع كل نمط.</summary>
    Task<SalesBillsReport> GetBillsAsync(SalesBillsFilter filter, CancellationToken ct = default);

    /// <summary>الأرباح حسب أي أبعاد: المواد أو الزبائن أو المندوبين أو الأشهر وغيرها.</summary>
    Task<ProfitReport> GetProfitsAsync(ProfitFilter filter, CancellationToken ct = default);

    /// <summary>قيمة كل مادة في كل نمط، ونتيجتها مع بضاعة أول المدة وآخرها.</summary>
    Task<MaterialResultsReport> GetMaterialResultsAsync(MaterialResultsFilter filter, CancellationToken ct = default);

    /// <summary>ما باعه مستودع مقابل ما في المستودع الذي يغذّيه.</summary>
    Task<IReadOnlyList<StoreSalesRow>> GetStoreSalesAsync(StoreSalesFilter filter, CancellationToken ct = default);

    /// <summary>كلفة المبيعات بعد توزيع مصاريف البيع عليها.</summary>
    Task<SalesCostReport> GetSalesCostAsync(SalesCostFilter filter, CancellationToken ct = default);

    /// <summary>ما باعه مندوب وما قبضه.</summary>
    Task<SalesmanReport> GetSalesmanAsync(SalesmanFilter filter, CancellationToken ct = default);
}
