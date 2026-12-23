using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>التقارير الأساسية. تُحسب من القيود المرحّلة، وبالعملة الأساسية.</summary>
public interface IReportService
{
    /// <summary>ميزان المراجعة: كل حساب له رصيد سابق أو حركة في الفترة.</summary>
    Task<TrialBalance> GetTrialBalanceAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);

    /// <summary>كشف حساب. إذا كان للحساب أبناء يشملهم الكشف كلهم.</summary>
    Task<AccountStatement> GetAccountStatementAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);

    /// <summary>رصيد المواد في المستودعات. القيمة بالسعر الوسطي الحالي.</summary>
    Task<IReadOnlyList<StockRow>> GetStockAsync(Guid? storeId = null, Guid? materialId = null, CancellationToken ct = default);
}
