using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الوثائق التي قد تُطلب مع الطلبيات.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/order-documents")]
public sealed class OrderDocumentsController(IOrderDocumentService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<OrderDocumentResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(OrderDocumentRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, OrderDocumentRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>يُرفض إذا كانت الوثيقة مطلوبة في نمط أو أُنجزت في طلبية.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
