using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>حالات الطلبيات. لكل من طلبيات البيع والشراء حالاتها وترتيبها.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/order-states")]
public sealed class OrderStatesController(IOrderStateService service) : ControllerBase
{
    /// <summary>الحالات بترتيبها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<OrderStateResponse>> GetAll([FromQuery] OrderDirection? direction, CancellationToken ct) =>
        service.GetAllAsync(direction, ct);

    [HttpGet("{id:guid}")]
    public Task<OrderStateResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة حالة بعد آخر حالات جهتها. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(OrderStateRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, OrderStateRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>إعادة ترتيب كل حالات الجهة.</summary>
    [HttpPut("sequence")]
    public Task SetSequence(OrderStateSequenceRequest request, CancellationToken ct) =>
        service.SetSequenceAsync(request, ct);

    /// <summary>يُرفض إذا كانت الحالة في نمط أو طلبية.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
