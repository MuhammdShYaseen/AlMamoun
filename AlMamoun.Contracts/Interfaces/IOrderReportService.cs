using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقارير الطلبيات. معلومات طلبية واحدة وحالاتها ووثائقها في IOrderService.GetAsync.</summary>
public interface IOrderReportService
{
    /// <summary>الطلبيات وما أُنجز منها وما بقي وقيمته، وما في كل حالة.</summary>
    Task<OrdersReport> GetOrdersAsync(OrdersReportFilter filter, CancellationToken ct = default);

    /// <summary>باقي طلبيات كل زبون مع رصيد حسابه.</summary>
    Task<IReadOnlyList<CustomerOrdersRow>> GetCustomersAsync(OrderReportFilter filter, CancellationToken ct = default);

    /// <summary>كل نقل بين الحالات.</summary>
    Task<IReadOnlyList<OrderMoveRow>> GetMovesAsync(OrderMovesFilter filter, CancellationToken ct = default);

    /// <summary>مدة وصول كل طلبية إلى كل حالة، وتأخرها عن المتفق عليه.</summary>
    Task<OrderLeadTimeReport> GetLeadTimesAsync(OrderReportFilter filter, CancellationToken ct = default);

    /// <summary>الوثائق المطلوبة في كل طلبية، وما أُنجز منها.</summary>
    Task<IReadOnlyList<OrderDocumentsRow>> GetDocumentsAsync(OrderDocumentsFilter filter, CancellationToken ct = default);

    /// <summary>الطلبيات التي تنتظر موافقات.</summary>
    Task<IReadOnlyList<WaitingOrderRow>> GetWaitingApprovalsAsync(OrderApprovalsFilter filter, CancellationToken ct = default);

    /// <summary>من وافق ومتى.</summary>
    Task<IReadOnlyList<OrderDecisionRow>> GetDecisionsAsync(OrderDecisionsFilter filter, CancellationToken ct = default);

    /// <summary>صافي كل طلبية آجلة وما دُفع منها وما صدر به فواتير.</summary>
    Task<IReadOnlyList<OrderPaymentsRow>> GetPaymentsAsync(OrderPaymentsFilter filter, CancellationToken ct = default);

    /// <summary>المقبوضات والمدفوعات المتوقعة من الطلبيات في كل فترة.</summary>
    Task<OrderCashFlowReport> GetCashFlowAsync(OrderCashFlowFilter filter, CancellationToken ct = default);

    /// <summary>الطلبية ثم الفواتير المولّدة منها بترتيب تاريخها.</summary>
    Task<IReadOnlyList<OrderBillRow>> GetBillsAsync(Guid orderId, ReportUnit unit = ReportUnit.Default, Guid? currencyId = null, CancellationToken ct = default);
}
