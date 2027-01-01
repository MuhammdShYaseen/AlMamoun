using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سطح المكتب عند المستخدم الحالي: العرض الدوري للوحات، وتنبيهات الطلبيات المتأخرة.</summary>
[ApiController, Screen]
[Route("api/desktop")]
public sealed class DesktopController(IDesktopService service) : ControllerBase
{
    /// <summary>كل العروض الدورية للمستخدم مع لوحاتها.</summary>
    [HttpGet("schedules")]
    public Task<IReadOnlyList<DesktopScheduleResponse>> GetSchedules(CancellationToken ct) =>
        service.GetSchedulesAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("schedules")]
    public Task<Guid> CreateSchedule(DesktopScheduleRequest request, CancellationToken ct) =>
        service.CreateScheduleAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("schedules/{id:guid}")]
    public Task UpdateSchedule(Guid id, DesktopScheduleRequest request, CancellationToken ct) =>
        service.UpdateScheduleAsync(id, request, ct);

    /// <summary>حذف العرض مع لوحاته.</summary>
    [HttpDelete("schedules/{id:guid}")]
    public Task DeleteSchedule(Guid id, CancellationToken ct) =>
        service.DeleteScheduleAsync(id, ct);

    /// <summary>إعدادات لوحة الطلبيات المتأخرة.</summary>
    [HttpGet("order-alerts")]
    public Task<OrderAlertSettingsResponse> GetOrderAlerts(CancellationToken ct) =>
        service.GetOrderAlertsAsync(ct);

    /// <summary>تعديل الإعدادات. الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("order-alerts")]
    public Task UpdateOrderAlerts(OrderAlertSettingsRequest request, CancellationToken ct) =>
        service.UpdateOrderAlertsAsync(request, ct);
}
