using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الموافقات على الطلبيات. لا تُنقل كميات الطلبية قبل اكتمال موافقاتها.</summary>
[ApiController, Screen]
[Route("api/orders")]
public sealed class OrderApprovalsController(IOrderApprovalService service) : ControllerBase
{
    /// <summary>الموافقات المطلوبة، ومن وافق منها، ومن يستطيع الموافقة عنهم، وسجل القرارات.</summary>
    [HttpGet("{orderId:guid}/approvals")]
    public Task<OrderApprovalsResponse> Get(Guid orderId, CancellationToken ct) =>
        service.GetAsync(orderId, ct);

    /// <summary>موافقة أو إلغاؤها. تعيد حالة موافقات الطلبية بعدها.</summary>
    [HttpPost("{orderId:guid}/approvals")]
    public Task<OrderApprovalState> Decide(Guid orderId, OrderApprovalRequest request, CancellationToken ct) =>
        service.DecideAsync(orderId, request, ct);

    /// <summary>بدء الموافقات من جديد بموافقي النمط الحاليين.</summary>
    [HttpPost("{orderId:guid}/approvals/reset")]
    public Task Reset(Guid orderId, CancellationToken ct) =>
        service.ResetAsync(orderId, ct);

    /// <summary>تطبيق موافقي الأنماط الحاليين على الطلبيات المفتوحة. تعيد عدد الطلبيات التي تغيّرت.</summary>
    [HttpPost("approvals/sync"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<int> Sync(OrderApprovalSyncRequest request, CancellationToken ct) =>
        service.SyncAsync(request, ct);
}
