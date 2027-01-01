using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>جرد المواد وحركتها الإجمالية وحدودها. الأبعاد تُرسل في by مكررة، مثل by=Material&amp;by=Store.</summary>
[ApiController, Screen(PermissionSubject.StockReports)]
[Route("api/stock-reports")]
public sealed class StockReportsController(IStockReportService service) : ControllerBase
{
    /// <summary>الجرد المالي. مع from يظهر أول المدة وما دخل وما خرج.</summary>
    [HttpGet("inventory")]
    public Task<StockInventory> GetInventory([FromQuery] StockInventoryFilter filter, CancellationToken ct) => service.GetInventoryAsync(filter, ct);

    /// <summary>مجاميع الإدخال والإخراج حسب أي أبعاد وفترات، والأكثر حركة مع order وtop.</summary>
    [HttpGet("movement")]
    public Task<StockMovementReport> GetMovement([FromQuery] StockMovementFilter filter, CancellationToken ct) => service.GetMovementAsync(filter, ct);

    /// <summary>الكميات مقابل الحدود الدنيا والقصوى وحد الطلب.</summary>
    [HttpGet("limits")]
    public Task<IReadOnlyList<StockLimitsRow>> GetLimits([FromQuery] StockLimitsFilter filter, CancellationToken ct) => service.GetLimitsAsync(filter, ct);

    /// <summary>المواد الراكدة.</summary>
    [HttpGet("idle")]
    public Task<IReadOnlyList<IdleMaterialRow>> GetIdle([FromQuery] IdleMaterialsFilter filter, CancellationToken ct) => service.GetIdleAsync(filter, ct);

    /// <summary>ما أُخرج قبل أن يدخل.</summary>
    [HttpGet("negative")]
    public Task<NegativeStockReport> GetNegative([FromQuery] StockReportFilter filter, CancellationToken ct) => service.GetNegativeAsync(filter, ct);

    /// <summary>قيمة المخزون في يوم بأسعار البيع، ومطابقتها مع رصيد حساب.</summary>
    [HttpGet("value")]
    public Task<StockValueReport> GetValue([FromQuery] StockValueFilter filter, CancellationToken ct) => service.GetValueAsync(filter, ct);
}
