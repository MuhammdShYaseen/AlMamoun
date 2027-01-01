using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>التقارير. الأرقام بالعملة الأساسية.</summary>
[ApiController, Screen]
[Route("api/reports")]
public sealed class ReportsController(IReportService service) : ControllerBase
{
    /// <summary>ميزان المراجعة.</summary>
    [HttpGet("trial-balance"), Screen(PermissionSubject.AccountReports)]
    public Task<TrialBalance> GetTrialBalance(DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        service.GetTrialBalanceAsync(from, to, ct);

    /// <summary>كشف حساب، ويشمل أبناءه إن وجدوا.</summary>
    [HttpGet("account-statement/{accountId:guid}"), Screen(PermissionSubject.AccountReports)]
    public Task<AccountStatement> GetAccountStatement(Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        service.GetAccountStatementAsync(accountId, from, to, ct);

    /// <summary>رصيد حساب في فترة، بأي عملة، ولمركز كلفة أو حساب مقابل محدد إذا طُلب.</summary>
    [HttpGet("account-balance/{accountId:guid}")]
    public Task<AccountBalance> GetAccountBalance(
        Guid accountId, DateTime? from = null, DateTime? to = null, Guid? currencyId = null, Guid? costCenterId = null,
        Guid? contraAccountId = null, bool includeUnposted = false, CancellationToken ct = default) =>
        service.GetAccountBalanceAsync(accountId, from, to, currencyId, costCenterId, contraAccountId, includeUnposted, ct);

    /// <summary>كمية مادة واحدة مفصّلة حسب المستودع أو الصلاحية أو الفئة أو مركز الكلفة أو الفرع.</summary>
    [HttpGet("material-quantities/{materialId:guid}")]
    public Task<IReadOnlyList<MaterialQuantityRow>> GetMaterialQuantities(
        Guid materialId, Guid? storeId = null, bool byStore = true, bool byExpireDate = false, bool byClass = false,
        bool byCostCenter = false, Guid? branchId = null, bool byBranch = false, CancellationToken ct = default) =>
        service.GetMaterialQuantitiesAsync(materialId, storeId, byStore, byExpireDate, byClass, byCostCenter, branchId, byBranch, ct);

    /// <summary>حسميات الفواتير وإضافاتها على مستوى الفاتورة، لا حسميات الأقلام.</summary>
    /// <param name="accountId">يشمل ما تحته.</param>
    [HttpGet("bill-adjustments"), Screen(PermissionSubject.SalesReports)]
    public Task<IReadOnlyList<BillAdjustmentRow>> GetBillAdjustments(
        DateTime? from = null, DateTime? to = null, Guid? billTypeId = null, Guid? accountId = null, Guid? customerId = null, CancellationToken ct = default) =>
        service.GetBillAdjustmentsAsync(from, to, billTypeId, accountId, customerId, ct);

    /// <summary>رصيد المواد في المستودعات.</summary>
    [HttpGet("stock"), Screen(PermissionSubject.StockReports)]
    public Task<IReadOnlyList<StockRow>> GetStock(
        Guid? storeId = null, Guid? materialId = null, Guid? conditionId = null, CancellationToken ct = default) =>
        service.GetStockAsync(storeId, materialId, conditionId, ct);
}
