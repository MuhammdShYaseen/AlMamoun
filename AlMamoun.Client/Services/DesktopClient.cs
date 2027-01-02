using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class DesktopClient(AlMamounConnection api) : IDesktopService
{
    public Task<IReadOnlyList<DesktopScheduleResponse>> GetSchedulesAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DesktopScheduleResponse>>("api/desktop/schedules", ct);

    public Task<Guid> CreateScheduleAsync(DesktopScheduleRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/desktop/schedules", ct, request);

    public Task UpdateScheduleAsync(Guid id, DesktopScheduleRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/desktop/schedules/{id}", ct, request);

    public Task DeleteScheduleAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/desktop/schedules/{id}", ct);

    public Task<OrderAlertSettingsResponse> GetOrderAlertsAsync(CancellationToken ct = default) =>
        api.GetAsync<OrderAlertSettingsResponse>("api/desktop/order-alerts", ct);

    public Task UpdateOrderAlertsAsync(OrderAlertSettingsRequest request, CancellationToken ct = default) =>
        api.PutAsync("api/desktop/order-alerts", ct, request);
}
