using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>من ينوب عن مستخدم آخر في الموافقة على الطلبيات.</summary>
[ApiController, Screen(PermissionSubject.OrderUsers)]
[Route("api/order-alternative-users")]
public sealed class OrderAlternativeUsersController(IOrderAlternativeUserService service) : ControllerBase
{
    /// <summary>كل البطاقات، أو بطاقات مستخدم أصيلاً كان أو بديلاً.</summary>
    [HttpGet]
    public Task<IReadOnlyList<OrderAlternativeUserResponse>> GetAll([FromQuery] Guid? userId, CancellationToken ct) =>
        service.GetAllAsync(userId, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(OrderAlternativeUserRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, OrderAlternativeUserRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>يُرفض إذا وافق البديل بالبطاقة على طلبية.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
