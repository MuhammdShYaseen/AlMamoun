using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أشكال التقارير عند المستخدم الحالي: الأشكال المحفوظة، وآخر حالة لكل شاشة، وترتيب أنماط الفواتير.</summary>
[ApiController, Screen]
[Route("api/report-layouts")]
public sealed class ReportLayoutsController(IReportLayoutService service) : ControllerBase
{
    /// <summary>أشكال المستخدم وما شاركه غيره، لتقرير واحد أو لكل التقارير.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ReportLayoutResponse>> GetList(int? reportId, CancellationToken ct) =>
        service.GetListAsync(reportId, ct);

    /// <summary>شكل واحد مع محتواه.</summary>
    [HttpGet("{id:guid}")]
    public Task<ReportLayoutDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(ReportLayoutRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, ReportLayoutRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. لا يحذفه إلا صاحبه.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>آخر حالة تركها المستخدم في التقرير. المصدر هو النمط الذي فُتح له التقرير إن وُجد.</summary>
    [HttpGet("states/{reportId:int}")]
    public Task<ReportStateResponse> GetState(int reportId, Guid? sourceId, CancellationToken ct) =>
        service.GetStateAsync(reportId, sourceId, ct);

    /// <summary>حفظ حالة التقرير مكان السابقة.</summary>
    [HttpPut("states/{reportId:int}")]
    public Task SaveState(int reportId, ReportStateRequest request, Guid? sourceId, CancellationToken ct) =>
        service.SaveStateAsync(reportId, request, sourceId, ct);

    /// <summary>إعادة التقرير إلى حالته الأولى.</summary>
    [HttpDelete("states/{reportId:int}")]
    public Task ClearState(int reportId, Guid? sourceId, CancellationToken ct) =>
        service.ClearStateAsync(reportId, sourceId, ct);

    /// <summary>ترتيب أنماط الفواتير في تقرير. لا يظهر فيه نمط لم يُرتّب.</summary>
    [HttpGet("bill-type-order")]
    public Task<IReadOnlyList<BillTypeOrderResponse>> GetBillTypeOrder(string reportName, string category = "", CancellationToken ct = default) =>
        service.GetBillTypeOrderAsync(reportName, category, ct);

    /// <summary>حفظ الترتيب. القائمة المرسلة تحل محل السابقة كلها.</summary>
    [HttpPut("bill-type-order"), Screen(PermissionSubject.Settings, PermissionOperation.Modify)]
    public Task SetBillTypeOrder(string reportName, IReadOnlyList<Guid> billTypeIds, string category = "", CancellationToken ct = default) =>
        service.SetBillTypeOrderAsync(reportName, billTypeIds, category, ct);
}
