using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أنماط فواتير التجميع. كل نمط هو نمطا فاتورتين، إخراج المكوّنات وإدخال المادة المجمّعة، ونمط بيع اختياري.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/assembly-bill-types")]
public sealed class AssemblyBillTypesController(IAssemblyBillTypeService service) : ControllerBase
{
    /// <summary>كل الأنماط.</summary>
    [HttpGet]
    public Task<IReadOnlyList<AssemblyBillTypeResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>نمط واحد مع كل خيارات فاتورتيه.</summary>
    [HttpGet("{id:guid}")]
    public Task<AssemblyBillTypeDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة نمط مع نمطي فاتورتيه. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(AssemblyBillTypeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, AssemblyBillTypeRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف النمط مع نمطي فاتورتيه، ويبقى نمط البيع. يُرفض إذا استُعمل في فاتورة تجميع.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
