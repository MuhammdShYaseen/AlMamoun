using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تنسيقات طباعة الفواتير، وما يستعمله المستخدم منها لكل نمط.</summary>
[ApiController, Screen(PermissionSubject.BillLayouts)]
[Route("api/bill-layouts")]
public sealed class BillLayoutsController(IBillLayoutService service) : ControllerBase
{
    /// <summary>القائمة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BillLayoutSummary>> GetList(CancellationToken ct) =>
        service.GetListAsync(ct);

    /// <summary>سجل واحد كاملاً.</summary>
    [HttpGet("{id:guid}")]
    public Task<BillLayoutDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(BillLayoutRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, BillLayoutRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>التنسيق الذي يطبع به المستخدم الحالي فواتير النمط.</summary>
    [HttpGet("options/{billTypeId:guid}")]
    public Task<BillPrintOptionResponse> GetOption(Guid billTypeId, CancellationToken ct) =>
        service.GetOptionAsync(billTypeId, ct);

    /// <summary>اختيار التنسيق ونسخه الإضافية.</summary>
    [HttpPut("options/{billTypeId:guid}"), Screen]
    public Task SetOption(Guid billTypeId, BillPrintOptionRequest request, CancellationToken ct) =>
        service.SetOptionAsync(billTypeId, request, ct);

    /// <summary>إلغاء الاختيار.</summary>
    [HttpDelete("options/{billTypeId:guid}"), Screen]
    public Task ClearOption(Guid billTypeId, CancellationToken ct) =>
        service.ClearOptionAsync(billTypeId, ct);
}
