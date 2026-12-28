using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الموافقات على الطلبيات. الطلبية التي تلزمها موافقات لا تُنقل كمياتها قبل اكتمالها.</summary>
public interface IOrderApprovalService
{
    /// <summary>الموافقات المطلوبة على الطلبية، ومن وافق منها، وسجل القرارات.</summary>
    Task<OrderApprovalsResponse> GetAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>موافقة أو إلغاؤها. تعيد حالة موافقات الطلبية بعدها.</summary>
    Task<OrderApprovalState> DecideAsync(Guid orderId, OrderApprovalRequest request, CancellationToken ct = default);

    /// <summary>بدء الموافقات من جديد بموافقي النمط الحاليين.</summary>
    Task ResetAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>تطبيق موافقي الأنماط الحاليين على الطلبيات المفتوحة. تعيد عدد الطلبيات التي تغيّرت.</summary>
    Task<int> SyncAsync(OrderApprovalSyncRequest request, CancellationToken ct = default);
}
