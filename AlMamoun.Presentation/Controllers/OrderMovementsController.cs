using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>نقل كميات الطلبيات بين حالاتها، وتوليد فواتيرها.</summary>
[ApiController, Screen]
[Route("api/orders")]
public sealed class OrderMovementsController(IOrderMovementService service) : ControllerBase
{
    /// <summary>ما نُقل من الطلبية، بترتيبه.</summary>
    [HttpGet("{orderId:guid}/movements")]
    public Task<IReadOnlyList<OrderMovementResponse>> GetList(Guid orderId, CancellationToken ct) =>
        service.GetListAsync(orderId, ct);

    /// <summary>نقل كميات من حالة إلى أخرى، مع الفاتورة أو المناقلة التي تولّدها الحالة الجديدة. حذف الفاتورة يعيد الكميات.</summary>
    [HttpPost("{orderId:guid}/movements")]
    public Task<OrderMoveResult> Move(Guid orderId, OrderMoveRequest request, CancellationToken ct) =>
        service.MoveAsync(orderId, request, ct);

    /// <summary>طلبيات مادة المفتوحة في كل مستودع، ورصيدها بعد تسليمها واستلامها.</summary>
    [HttpGet("materials/{materialId:guid}")]
    public Task<IReadOnlyList<OrderedMaterialRow>> GetMaterial(Guid materialId, [FromQuery] MaterialUnit? unit, CancellationToken ct) =>
        service.GetMaterialAsync(materialId, unit, ct);

    /// <summary>إصلاح حركات الطلبيات القادمة من ملف قديم.</summary>
    [HttpPost("repair"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<OrderRepairResult> Repair(CancellationToken ct) =>
        service.RepairAsync(ct);
}
