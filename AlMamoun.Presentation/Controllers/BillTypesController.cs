using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أنماط الفواتير.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/bill-types")]
public sealed class BillTypesController(IBillTypeService service) : ControllerBase
{
    /// <summary>كل الأنماط.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BillTypeResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>بطاقة نمط كاملة.</summary>
    [HttpGet("{id:guid}")]
    public Task<BillTypeDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(BillTypeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, BillTypeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان النمط مستخدماً، أو كان من أنماط النظام.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
