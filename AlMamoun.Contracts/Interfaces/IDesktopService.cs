using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>سطح المكتب عند المستخدم الحالي: العرض الدوري للوحات، وتنبيهات الطلبيات المتأخرة.</summary>
public interface IDesktopService
{
    /// <summary>كل العروض الدورية للمستخدم مع لوحاتها.</summary>
    Task<IReadOnlyList<DesktopScheduleResponse>> GetSchedulesAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateScheduleAsync(DesktopScheduleRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateScheduleAsync(Guid id, DesktopScheduleRequest request, CancellationToken ct = default);

    /// <summary>حذف العرض مع لوحاته.</summary>
    Task DeleteScheduleAsync(Guid id, CancellationToken ct = default);

    /// <summary>إعدادات لوحة الطلبيات المتأخرة.</summary>
    Task<OrderAlertSettingsResponse> GetOrderAlertsAsync(CancellationToken ct = default);

    /// <summary>تعديل الإعدادات. الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateOrderAlertsAsync(OrderAlertSettingsRequest request, CancellationToken ct = default);
}
