using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير المواد المطلوبة. الأبعاد تُرسل في by مكررة، مثل by=Customer&amp;by=Material.</summary>
[ApiController, Screen(PermissionSubject.OrderReports)]
[Route("api/order-material-reports")]
public sealed class OrderMaterialReportsController(IOrderMaterialReportService service) : ControllerBase
{
    /// <summary>المواد المطلوبة حسب أي أبعاد.</summary>
    [HttpGet("demand")]
    public Task<OrderDemandReport> GetDemand([FromQuery] OrderDemandFilter filter, CancellationToken ct) => service.GetDemandAsync(filter, ct);

    /// <summary>أثر الطلبيات على المخزون، والمواد التي ستنقص عن حدودها.</summary>
    [HttpGet("stock")]
    public Task<IReadOnlyList<OrderStockRow>> GetStock([FromQuery] OrderStockFilter filter, CancellationToken ct) => service.GetStockAsync(filter, ct);

    /// <summary>المواد الواردة حسب مواعيدها.</summary>
    [HttpGet("arrivals")]
    public Task<OrderArrivalsReport> GetArrivals([FromQuery] OrderArrivalsFilter filter, CancellationToken ct) => service.GetArrivalsAsync(filter, ct);

    /// <summary>حركة خطط الشراء.</summary>
    [HttpGet("planned-purchases")]
    public Task<IReadOnlyList<PlannedPurchaseRow>> GetPlannedPurchases([FromQuery] PlannedPurchasesFilter filter, CancellationToken ct) => service.GetPlannedPurchasesAsync(filter, ct);
}
