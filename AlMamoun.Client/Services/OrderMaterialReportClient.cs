using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class OrderMaterialReportClient(AlMamounConnection api) : IOrderMaterialReportService
{
    public Task<OrderDemandReport> GetDemandAsync(OrderDemandFilter filter, CancellationToken ct = default) =>
        api.GetAsync<OrderDemandReport>("api/order-material-reports/demand" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderStockRow>> GetStockAsync(OrderStockFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderStockRow>>("api/order-material-reports/stock" + new Query().Add(filter), ct);

    public Task<OrderArrivalsReport> GetArrivalsAsync(OrderArrivalsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<OrderArrivalsReport>("api/order-material-reports/arrivals" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<PlannedPurchaseRow>> GetPlannedPurchasesAsync(PlannedPurchasesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PlannedPurchaseRow>>("api/order-material-reports/planned-purchases" + new Query().Add(filter), ct);
}
