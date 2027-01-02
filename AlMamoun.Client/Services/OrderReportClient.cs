using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class OrderReportClient(AlMamounConnection api) : IOrderReportService
{
    public Task<OrdersReport> GetOrdersAsync(OrdersReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<OrdersReport>("api/order-reports/orders" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<CustomerOrdersRow>> GetCustomersAsync(OrderReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CustomerOrdersRow>>("api/order-reports/customers" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderMoveRow>> GetMovesAsync(OrderMovesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderMoveRow>>("api/order-reports/moves" + new Query().Add(filter), ct);

    public Task<OrderLeadTimeReport> GetLeadTimesAsync(OrderReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<OrderLeadTimeReport>("api/order-reports/lead-times" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderDocumentsRow>> GetDocumentsAsync(OrderDocumentsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderDocumentsRow>>("api/order-reports/documents" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<WaitingOrderRow>> GetWaitingApprovalsAsync(OrderApprovalsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<WaitingOrderRow>>("api/order-reports/waiting-approvals" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderDecisionRow>> GetDecisionsAsync(OrderDecisionsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderDecisionRow>>("api/order-reports/decisions" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderPaymentsRow>> GetPaymentsAsync(OrderPaymentsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderPaymentsRow>>("api/order-reports/payments" + new Query().Add(filter), ct);

    public Task<OrderCashFlowReport> GetCashFlowAsync(OrderCashFlowFilter filter, CancellationToken ct = default) =>
        api.GetAsync<OrderCashFlowReport>("api/order-reports/cash-flow" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<OrderBillRow>> GetBillsAsync(Guid orderId, ReportUnit unit = ReportUnit.Default, Guid? currencyId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderBillRow>>($"api/order-reports/{orderId}/bills" + new Query().Add("unit", unit).Add("currencyId", currencyId), ct);
}
