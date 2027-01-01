using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقييم المخزون بكل طرق التسعير، وكلفة الإخراج حسب الوارد أولاً صادر أولاً.</summary>
[ApiController, Screen(PermissionSubject.CostPrices)]
[Route("api/inventory-costs")]
public sealed class InventoryCostsController(IInventoryCostService service) : ControllerBase
{
    /// <summary>كمية كل مادة وكل أسعارها، وقيمتها بالطريقة المطلوبة.</summary>
    [HttpGet("valuation")]
    public Task<InventoryValuation> GetValuation([FromQuery] InventoryValuationFilter filter, CancellationToken ct) =>
        service.GetValuationAsync(filter, ct);

    /// <summary>وسطي شراء المادة في آخر عدد من الأيام، أو قبلها إذا لم يكن فيها شراء.</summary>
    [HttpGet("materials/{materialId:guid}/historical-cost")]
    public Task<HistoricalCost> GetHistoricalCost(Guid materialId, int days = 30, CancellationToken ct = default) =>
        service.GetHistoricalCostAsync(materialId, days, ct);

    /// <summary>كلفة كل قلم خرج في فترة، حسب الوارد أولاً صادر أولاً في مستودعه.</summary>
    [HttpGet("issues")]
    public Task<IReadOnlyList<StockIssueRow>> GetIssues([FromQuery] StockIssueFilter filter, CancellationToken ct) =>
        service.GetIssuesAsync(filter, ct);

    /// <summary>كتابة هذه الكلفة في فواتير الإخراج والمناقلات نفسها، وإعادة توليد قيودها. تُرفض إذا خرجت كمية قبل دخولها.</summary>
    [HttpPost("issues/reprice"), Screen(PermissionSubject.CostPrices, PermissionOperation.Modify)]
    public Task<RepriceIssuesResult> RepriceIssues(RepriceIssuesRequest request, CancellationToken ct) =>
        service.RepriceIssuesAsync(request, ct);
}
