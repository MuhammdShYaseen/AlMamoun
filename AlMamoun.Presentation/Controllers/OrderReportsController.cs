using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير الطلبيات.</summary>
[ApiController, Screen(PermissionSubject.OrderReports)]
[Route("api/order-reports")]
public sealed class OrderReportsController(IOrderReportService service) : ControllerBase
{
    /// <summary>الطلبيات: المطلوب والمنجز والباقي ونسبة التنفيذ، والجاهز للتسليم مع readiness.</summary>
    [HttpGet("orders")]
    public Task<OrdersReport> GetOrders([FromQuery] OrdersReportFilter filter, CancellationToken ct) => service.GetOrdersAsync(filter, ct);

    /// <summary>باقي طلبيات كل زبون مع رصيد حسابه.</summary>
    [HttpGet("customers")]
    public Task<IReadOnlyList<CustomerOrdersRow>> GetCustomers([FromQuery] OrderReportFilter filter, CancellationToken ct) => service.GetCustomersAsync(filter, ct);

    /// <summary>حركة الكميات بين الحالات.</summary>
    [HttpGet("moves")]
    public Task<IReadOnlyList<OrderMoveRow>> GetMoves([FromQuery] OrderMovesFilter filter, CancellationToken ct) => service.GetMovesAsync(filter, ct);

    /// <summary>مدة التنفيذ والتأخر.</summary>
    [HttpGet("lead-times")]
    public Task<OrderLeadTimeReport> GetLeadTimes([FromQuery] OrderReportFilter filter, CancellationToken ct) => service.GetLeadTimesAsync(filter, ct);

    /// <summary>وثائق الطلبيات.</summary>
    [HttpGet("documents")]
    public Task<IReadOnlyList<OrderDocumentsRow>> GetDocuments([FromQuery] OrderDocumentsFilter filter, CancellationToken ct) => service.GetDocumentsAsync(filter, ct);

    /// <summary>الطلبيات التي تنتظر موافقات.</summary>
    [HttpGet("waiting-approvals")]
    public Task<IReadOnlyList<WaitingOrderRow>> GetWaitingApprovals([FromQuery] OrderApprovalsFilter filter, CancellationToken ct) => service.GetWaitingApprovalsAsync(filter, ct);

    /// <summary>حركة الموافقات بتاريخها.</summary>
    [HttpGet("decisions")]
    public Task<IReadOnlyList<OrderDecisionRow>> GetDecisions([FromQuery] OrderDecisionsFilter filter, CancellationToken ct) => service.GetDecisionsAsync(filter, ct);

    /// <summary>مدفوعات الطلبيات الآجلة.</summary>
    [HttpGet("payments")]
    public Task<IReadOnlyList<OrderPaymentsRow>> GetPayments([FromQuery] OrderPaymentsFilter filter, CancellationToken ct) => service.GetPaymentsAsync(filter, ct);

    /// <summary>التدفق النقدي المتوقع.</summary>
    [HttpGet("cash-flow")]
    public Task<OrderCashFlowReport> GetCashFlow([FromQuery] OrderCashFlowFilter filter, CancellationToken ct) => service.GetCashFlowAsync(filter, ct);

    /// <summary>طلبية وفواتيرها.</summary>
    [HttpGet("{orderId:guid}/bills")]
    public Task<IReadOnlyList<OrderBillRow>> GetBills(Guid orderId, ReportUnit unit = ReportUnit.Default, Guid? currencyId = null, CancellationToken ct = default) => service.GetBillsAsync(orderId, unit, currencyId, ct);
}
