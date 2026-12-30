using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>حركة المواد قلماً قلماً، والمناقلات، وأسعار الشراء.</summary>
public interface IMaterialMoveReportService
{
    /// <summary>حركة مادة واحدة مع الكمية بعد كل قلم.</summary>
    Task<MaterialLedger> GetLedgerAsync(Guid materialId, MaterialLedgerFilter filter, CancellationToken ct = default);

    /// <summary>أقلام أي مواد، مع مقارنة أسعارها إن طُلبت.</summary>
    Task<MaterialMovesReport> GetMovesAsync(MaterialMovesFilter filter, CancellationToken ct = default);

    /// <summary>المناقلات وأقلامها. المستودع ومركز الكلفة والحساب لأي من الطرفين.</summary>
    /// <param name="method">قيمة الأقلام بهذا السعر بدل سعر المناقلة.</param>
    Task<IReadOnlyList<TransferMovementRow>> GetTransfersAsync(StockReportFilter filter, InventoryPriceMethod? method = null, CancellationToken ct = default);

    /// <summary>أقل أسعار الشراء. إذا لم تُرسل أنماط ففواتير المشتريات.</summary>
    Task<IReadOnlyList<LowestPurchasePriceRow>> GetLowestPurchasePricesAsync(StockReportFilter filter, CancellationToken ct = default);

    /// <summary>الوسطي وآخر سعر وأعلى سعر لكل فرع وحده.</summary>
    Task<IReadOnlyList<BranchPriceRow>> GetBranchPricesAsync(StockReportFilter filter, bool byStore = false, CancellationToken ct = default);
}
