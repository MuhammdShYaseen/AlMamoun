using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أنماط المناقلات بين المستودعات. كل نمط هو نمطا فاتورتين: إخراج وإدخال.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/store-transfer-types")]
public sealed class StoreTransferTypesController(IStoreTransferTypeService service) : ControllerBase
{
    /// <summary>كل الأنماط.</summary>
    [HttpGet]
    public Task<IReadOnlyList<StoreTransferTypeResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>نمط واحد مع كل خيارات فاتورتيه.</summary>
    [HttpGet("{id:guid}")]
    public Task<StoreTransferTypeDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة نمط مع نمطي فاتورتيه. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(StoreTransferTypeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, StoreTransferTypeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف النمط مع نمطي فاتورتيه. يُرفض إذا استُعمل في مناقلة.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
