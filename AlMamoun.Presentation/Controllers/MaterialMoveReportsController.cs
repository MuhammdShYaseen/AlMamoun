using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>حركة المواد قلماً قلماً، والمناقلات، وأسعار الشراء.</summary>
[ApiController, Screen(PermissionSubject.StockReports)]
[Route("api/material-moves")]
public sealed class MaterialMoveReportsController(IMaterialMoveReportService service) : ControllerBase
{
    /// <summary>أقلام الفواتير، ومقارنة أسعارها مع compareWith.</summary>
    [HttpGet]
    public Task<MaterialMovesReport> GetMoves([FromQuery] MaterialMovesFilter filter, CancellationToken ct) => service.GetMovesAsync(filter, ct);

    /// <summary>حركة مادة واحدة مع الكمية بعد كل قلم.</summary>
    [HttpGet("ledger/{materialId:guid}")]
    public Task<MaterialLedger> GetLedger(Guid materialId, [FromQuery] MaterialLedgerFilter filter, CancellationToken ct) => service.GetLedgerAsync(materialId, filter, ct);

    /// <summary>المناقلات وأقلامها.</summary>
    [HttpGet("transfers")]
    public Task<IReadOnlyList<TransferMovementRow>> GetTransfers([FromQuery] StockReportFilter filter, InventoryPriceMethod? method = null, CancellationToken ct = default) =>
        service.GetTransfersAsync(filter, method, ct);

    /// <summary>أقل سعر شراء لكل مادة ومورّد.</summary>
    [HttpGet("lowest-purchase-prices")]
    public Task<IReadOnlyList<LowestPurchasePriceRow>> GetLowestPurchasePrices([FromQuery] StockReportFilter filter, CancellationToken ct) =>
        service.GetLowestPurchasePricesAsync(filter, ct);

    /// <summary>أسعار المواد في كل فرع وحده.</summary>
    [HttpGet("branch-prices")]
    public Task<IReadOnlyList<BranchPriceRow>> GetBranchPrices([FromQuery] StockReportFilter filter, bool byStore = false, CancellationToken ct = default) =>
        service.GetBranchPricesAsync(filter, byStore, ct);
}
