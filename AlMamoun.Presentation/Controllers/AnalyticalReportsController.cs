using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تصميم التقارير التحليلية: مجموعات، وتقارير، وبنود كل تقرير.</summary>
[ApiController, Screen(PermissionSubject.CustomReports)]
[Route("api/analytical-reports")]
public sealed class AnalyticalReportsController(IAnalyticalReportService service) : ControllerBase
{
    /// <summary>كل المجموعات وتقاريرها، دون البنود.</summary>
    [HttpGet("groups")]
    public Task<IReadOnlyList<AnalyticalReportGroupResponse>> GetGroups(CancellationToken ct) =>
        service.GetGroupsAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("groups")]
    public Task<Guid> CreateGroup(AnalyticalReportGroupRequest request, CancellationToken ct) =>
        service.CreateGroupAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("groups/{id:guid}")]
    public Task UpdateGroup(Guid id, AnalyticalReportGroupRequest request, CancellationToken ct) =>
        service.UpdateGroupAsync(id, request, ct);

    /// <summary>حذف المجموعة. يُرفض إذا كانت فيها تقارير.</summary>
    [HttpDelete("groups/{id:guid}")]
    public Task DeleteGroup(Guid id, CancellationToken ct) =>
        service.DeleteGroupAsync(id, ct);

    /// <summary>تقرير واحد مع بنوده.</summary>
    [HttpGet("{id:guid}")]
    public Task<AnalyticalReportDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(AnalyticalReportRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, AnalyticalReportRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف التقرير مع بنوده.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
