using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings.Customization;

namespace AlMamoun.Application.Settings;

/// <summary>سطح المكتب عند المستخدم الحالي: العرض الدوري للوحات، وتنبيهات الطلبيات المتأخرة.</summary>
public sealed class DesktopService(
    IRepository<DesktopSchedule> schedules,
    IRepository<OrderAlertSettings> alerts,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IDesktopService
{
    private readonly Guid _userId = currentUser.UserId;

    // ── العرض الدوري ─────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<DesktopScheduleResponse>> GetSchedulesAsync(CancellationToken ct = default) =>
        (await Mine().AsNoTracking().OrderBy(s => s.Name).ToListAsync(ct))
            .ConvertAll(s => new DesktopScheduleResponse(s.Id, s.Name, s.Period, s.IsActive, [.. s.Panels.OrderBy(p => p.Order).Select(p => p.Name)]));

    public Task<Guid> CreateScheduleAsync(DesktopScheduleRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var schedule = new DesktopSchedule(_userId, request.Name ?? "");
            await ApplyAsync(schedule, request, ct);
            await schedules.AddAsync(schedule, ct);
            return schedule.Id;
        }, ct);

    public Task UpdateScheduleAsync(Guid id, DesktopScheduleRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await GetMineAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteScheduleAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            schedules.Remove(await GetMineAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(DesktopSchedule schedule, DesktopScheduleRequest r, CancellationToken ct)
    {
        // سطح المكتب يعرض واحداً فقط
        if (r.IsActive == true)
            foreach (var other in await Mine().Where(s => s.IsActive).ToListAsync(ct))
                other.Update(isActive: false);
        schedule.Update(r.Name, r.Period, r.IsActive);
        if (r.Panels is not null)
            schedule.SetPanels(r.Panels);
    }

    private IQueryable<DesktopSchedule> Mine() => schedules.Query().Where(s => s.UserId == _userId);

    private async Task<DesktopSchedule> GetMineAsync(Guid id, CancellationToken ct) =>
        await Mine().FirstOrDefaultAsync(s => s.Id == id, ct) ?? throw RepositoryExtensions.NotFound<DesktopSchedule>();

    // ── تنبيهات الطلبيات المتأخرة ────────────────────────────────────────────

    public async Task<OrderAlertSettingsResponse> GetOrderAlertsAsync(CancellationToken ct = default)
    {
        var a = await FindAlertsAsync(ct) ?? new OrderAlertSettings(_userId);
        return new OrderAlertSettingsResponse(a.PartiallyPosted, a.NeverPosted, a.CalculationIntervalDays, a.SoundEnabled, a.SoundForNew,
            a.SoundForUpdated, a.SoundReminderHours);
    }

    public Task UpdateOrderAlertsAsync(OrderAlertSettingsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var settings = await FindAlertsAsync(ct);
            if (settings is null)
                await alerts.AddAsync(settings = new OrderAlertSettings(_userId), ct);
            settings.Update(request.PartiallyPosted, request.NeverPosted, request.CalculationIntervalDays, request.SoundEnabled,
                request.SoundForNew, request.SoundForUpdated, request.SoundReminderHours);
            return true;
        }, ct);

    private Task<OrderAlertSettings?> FindAlertsAsync(CancellationToken ct) =>
        alerts.Query().FirstOrDefaultAsync(a => a.UserId == _userId, ct);
}
