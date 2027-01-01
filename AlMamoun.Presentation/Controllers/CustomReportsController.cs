using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>التقارير التي يضيفها المستخدم إلى القوائم مع ملفات تصميمها.</summary>
[ApiController, Screen(PermissionSubject.CustomReports)]
[Route("api/custom-reports")]
public sealed class CustomReportsController(ICustomReportService service) : ControllerBase
{
    /// <summary>كل التقارير بترتيبها في القوائم، دون ملفات التصميم.</summary>
    [HttpGet]
    public Task<IReadOnlyList<CustomReportResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>تقرير واحد مع ملف تصميمه.</summary>
    [HttpGet("{id:guid}")]
    public Task<CustomReportDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(CustomReportRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, CustomReportRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف التقرير مع ملف تصميمه.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
