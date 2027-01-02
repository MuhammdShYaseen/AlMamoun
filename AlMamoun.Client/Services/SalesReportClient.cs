using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class SalesReportClient(AlMamounConnection api) : ISalesReportService
{
    public Task<SalesBillsReport> GetBillsAsync(SalesBillsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<SalesBillsReport>("api/sales-reports/bills" + new Query().Add(filter), ct);

    public Task<ProfitReport> GetProfitsAsync(ProfitFilter filter, CancellationToken ct = default) =>
        api.GetAsync<ProfitReport>("api/sales-reports/profits" + new Query().Add(filter), ct);

    public Task<MaterialResultsReport> GetMaterialResultsAsync(MaterialResultsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<MaterialResultsReport>("api/sales-reports/material-results" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<StoreSalesRow>> GetStoreSalesAsync(StoreSalesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StoreSalesRow>>("api/sales-reports/store-sales" + new Query().Add(filter), ct);

    public Task<SalesCostReport> GetSalesCostAsync(SalesCostFilter filter, CancellationToken ct = default) =>
        api.GetAsync<SalesCostReport>("api/sales-reports/sales-cost" + new Query().Add(filter), ct);

    public Task<SalesmanReport> GetSalesmanAsync(SalesmanFilter filter, CancellationToken ct = default) =>
        api.GetAsync<SalesmanReport>("api/sales-reports/salesman" + new Query().Add(filter), ct);
}
