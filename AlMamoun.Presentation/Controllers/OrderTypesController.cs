using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أنماط طلبيات البيع والشراء، مع حالاتها ووثائقها ومتلقي رسائلها.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/order-types")]
public sealed class OrderTypesController(IOrderTypeService service) : ControllerBase
{
    /// <summary>الأنماط بترتيبها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<OrderTypeResponse>> GetAll([FromQuery] OrderDirection? direction, CancellationToken ct) =>
        service.GetAllAsync(direction, ct);

    /// <summary>بطاقة نمط كاملة.</summary>
    [HttpGet("{id:guid}")]
    public Task<OrderTypeDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(OrderTypeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو، والقائمة المرسلة تحل محل السابقة كلها.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, OrderTypeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف النمط مع حالاته ووثائقه. يُرفض إذا كانت له طلبيات.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
