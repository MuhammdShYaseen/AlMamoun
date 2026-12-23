using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أنماط الفواتير.</summary>
[ApiController]
[Route("api/bill-types")]
public sealed class BillTypesController(IBillTypeService service) : ControllerBase
{
    /// <summary>كل الأنماط.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BillTypeResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(BillTypeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, BillTypeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
