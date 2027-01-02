using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class MaterialMoveReportClient(AlMamounConnection api) : IMaterialMoveReportService
{
    public Task<MaterialLedger> GetLedgerAsync(Guid materialId, MaterialLedgerFilter filter, CancellationToken ct = default) =>
        api.GetAsync<MaterialLedger>($"api/material-moves/ledger/{materialId}" + new Query().Add(filter), ct);

    public Task<MaterialMovesReport> GetMovesAsync(MaterialMovesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<MaterialMovesReport>("api/material-moves" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<TransferMovementRow>> GetTransfersAsync(StockReportFilter filter, InventoryPriceMethod? method = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<TransferMovementRow>>("api/material-moves/transfers" + new Query().Add(filter).Add("method", method), ct);

    public Task<IReadOnlyList<LowestPurchasePriceRow>> GetLowestPurchasePricesAsync(StockReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LowestPurchasePriceRow>>("api/material-moves/lowest-purchase-prices" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<BranchPriceRow>> GetBranchPricesAsync(StockReportFilter filter, bool byStore = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BranchPriceRow>>("api/material-moves/branch-prices" + new Query().Add(filter).Add("byStore", byStore), ct);
}
