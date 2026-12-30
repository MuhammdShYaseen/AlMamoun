using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>مطابقة حسابات المخزون مع قيمة البضاعة.</summary>
public interface IStockAccountCheckService
{
    /// <summary>أول يوم اختلفا فيه، والمواد والحسابات التي تحركت فيه.</summary>
    Task<StockAccountCheck> CheckAsync(StockAccountCheckFilter filter, CancellationToken ct = default);
}
