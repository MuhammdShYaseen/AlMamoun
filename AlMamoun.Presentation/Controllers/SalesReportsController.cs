using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>المبيعات وأرباحها. الأبعاد تُرسل في by مكررة، مثل by=MaterialGroup&amp;by=Month.</summary>
[ApiController, Screen(PermissionSubject.SalesReports)]
[Route("api/sales-reports")]
public sealed class SalesReportsController(ISalesReportService service) : ControllerBase
{
    /// <summary>فواتير المدة: النقدي والآجل والضريبة والربح لكل فاتورة، ومجموع كل نمط.</summary>
    [HttpGet("bills")]
    public Task<SalesBillsReport> GetBills([FromQuery] SalesBillsFilter filter, CancellationToken ct) => service.GetBillsAsync(filter, ct);

    /// <summary>أرباح المواد أو المجموعات أو الزبائن أو حساباتهم أو المندوبين أو الأيام أو الأشهر، أو أي أبعاد معاً.</summary>
    [HttpGet("profits")]
    public Task<ProfitReport> GetProfits([FromQuery] ProfitFilter filter, CancellationToken ct) => service.GetProfitsAsync(filter, ct);

    /// <summary>متاجرة كل مادة: قيمتها في كل نمط فواتير، ونتيجتها مع بضاعة أول المدة وآخرها.</summary>
    [HttpGet("material-results")]
    public Task<MaterialResultsReport> GetMaterialResults([FromQuery] MaterialResultsFilter filter, CancellationToken ct) => service.GetMaterialResultsAsync(filter, ct);

    /// <summary>ما باعه المستودع storeId مقابل ما في المستودع supplyStoreId الذي يغذّيه.</summary>
    [HttpGet("store-sales")]
    public Task<IReadOnlyList<StoreSalesRow>> GetStoreSales([FromQuery] StoreSalesFilter filter, CancellationToken ct) => service.GetStoreSalesAsync(filter, ct);

    /// <summary>كلفة المبيعات بعد توزيع مصاريف الحساب expenseAccountId على المواد المباعة.</summary>
    [HttpGet("sales-cost")]
    public Task<SalesCostReport> GetSalesCost([FromQuery] SalesCostFilter filter, CancellationToken ct) => service.GetSalesCostAsync(filter, ct);

    /// <summary>حركة مندوب: مبيعاته وهداياه وحسمياته ومقبوضاته من كل زبون.</summary>
    [HttpGet("salesman")]
    public Task<SalesmanReport> GetSalesman([FromQuery] SalesmanFilter filter, CancellationToken ct) => service.GetSalesmanAsync(filter, ct);
}
