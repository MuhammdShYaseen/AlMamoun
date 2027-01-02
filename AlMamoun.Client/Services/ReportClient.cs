using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class ReportClient(AlMamounConnection api) : IReportService
{
    public Task<TrialBalance> GetTrialBalanceAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        api.GetAsync<TrialBalance>("api/reports/trial-balance" + new Query().Add("from", from).Add("to", to), ct);

    public Task<AccountStatement> GetAccountStatementAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        api.GetAsync<AccountStatement>($"api/reports/account-statement/{accountId}" + new Query().Add("from", from).Add("to", to), ct);

    public Task<AccountBalance> GetAccountBalanceAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, Guid? currencyId = null, Guid? costCenterId = null,
        Guid? contraAccountId = null, bool includeUnposted = false, CancellationToken ct = default) =>
        api.GetAsync<AccountBalance>($"api/reports/account-balance/{accountId}" + new Query().Add("from", from).Add("to", to).Add("currencyId", currencyId)
            .Add("costCenterId", costCenterId).Add("contraAccountId", contraAccountId).Add("includeUnposted", includeUnposted), ct);

    public Task<IReadOnlyList<MaterialQuantityRow>> GetMaterialQuantitiesAsync(
        Guid materialId, Guid? storeId = null, bool byStore = true, bool byExpireDate = false, bool byClass = false,
        bool byCostCenter = false, Guid? branchId = null, bool byBranch = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialQuantityRow>>($"api/reports/material-quantities/{materialId}" + new Query().Add("storeId", storeId)
            .Add("byStore", byStore).Add("byExpireDate", byExpireDate).Add("byClass", byClass).Add("byCostCenter", byCostCenter).Add("branchId", branchId)
            .Add("byBranch", byBranch), ct);

    public Task<IReadOnlyList<BillAdjustmentRow>> GetBillAdjustmentsAsync(
        DateTime? from = null, DateTime? to = null, Guid? billTypeId = null, Guid? accountId = null, Guid? customerId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BillAdjustmentRow>>("api/reports/bill-adjustments" + new Query().Add("from", from).Add("to", to).Add("billTypeId", billTypeId)
            .Add("accountId", accountId).Add("customerId", customerId), ct);

    public Task<IReadOnlyList<StockRow>> GetStockAsync(
        Guid? storeId = null, Guid? materialId = null, Guid? conditionId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StockRow>>("api/reports/stock" + new Query().Add("storeId", storeId).Add("materialId", materialId)
            .Add("conditionId", conditionId), ct);
}
