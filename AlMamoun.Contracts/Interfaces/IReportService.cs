using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>التقارير الأساسية. تُحسب من القيود المرحّلة، وبالعملة الأساسية.</summary>
public interface IReportService
{
    /// <summary>ميزان المراجعة: كل حساب له رصيد سابق أو حركة في الفترة.</summary>
    Task<TrialBalance> GetTrialBalanceAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);

    /// <summary>كشف حساب. إذا كان للحساب أبناء يشملهم الكشف كلهم، والتجميعي يشمل فروعه.</summary>
    Task<AccountStatement> GetAccountStatementAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);

    /// <summary>رصيد حساب في فترة، بأي عملة، ولمركز كلفة أو حساب مقابل محدد إذا طُلب.</summary>
    /// <param name="currencyId">إذا لم تُرسل فالعملة الأساسية.</param>
    Task<AccountBalance> GetAccountBalanceAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, Guid? currencyId = null, Guid? costCenterId = null,
        Guid? contraAccountId = null, bool includeUnposted = false, CancellationToken ct = default);

    /// <summary>كمية مادة واحدة مفصّلة حسب المستودع أو الصلاحية أو الفئة أو مركز الكلفة أو الفرع. الكميات بالوحدة الأولى.</summary>
    /// <param name="storeId">إذا كان تجميعياً أو له أبناء يشملهم كلهم.</param>
    Task<IReadOnlyList<MaterialQuantityRow>> GetMaterialQuantitiesAsync(
        Guid materialId, Guid? storeId = null, bool byStore = true, bool byExpireDate = false, bool byClass = false,
        bool byCostCenter = false, Guid? branchId = null, bool byBranch = false, CancellationToken ct = default);

    /// <summary>حسميات الفواتير وإضافاتها على مستوى الفاتورة، لا حسميات الأقلام.</summary>
    /// <param name="accountId">يشمل ما تحته.</param>
    Task<IReadOnlyList<BillAdjustmentRow>> GetBillAdjustmentsAsync(
        DateTime? from = null, DateTime? to = null, Guid? billTypeId = null, Guid? accountId = null, Guid? customerId = null, CancellationToken ct = default);

    /// <summary>رصيد المواد في المستودعات. القيمة بالسعر الوسطي الحالي.</summary>
    /// <param name="conditionId">شرط مواد محفوظ.</param>
    Task<IReadOnlyList<StockRow>> GetStockAsync(
        Guid? storeId = null, Guid? materialId = null, Guid? conditionId = null, CancellationToken ct = default);
}
