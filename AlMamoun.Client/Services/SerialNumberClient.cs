using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class SerialNumberClient(AlMamounConnection api) : ISerialNumberService
{
    public Task<IReadOnlyList<SerialNumberRow>> GetInStockAsync(SerialNumberFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SerialNumberRow>>("api/serial-numbers" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<SerialMovementRow>> GetMovementsAsync(SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SerialMovementRow>>("api/serial-numbers/movements" + new Query().Add(filter).Add("includeUnposted", includeUnposted), ct);

    public Task<IReadOnlyList<SerialCounterpart>> GetCounterpartsAsync(Guid billId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SerialCounterpart>>($"api/serial-numbers/counterparts/{billId}", ct);

    public Task<IReadOnlyList<SerialNumberStatus>> GetStatusAsync(Guid materialId, IReadOnlyList<string> values, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<SerialNumberStatus>>($"api/serial-numbers/status/{materialId}", ct, values);

    public Task<IReadOnlyList<MissingSerialsRow>> GetMissingAsync(SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MissingSerialsRow>>("api/serial-numbers/missing" + new Query().Add(filter).Add("includeUnposted", includeUnposted), ct);

    public Task<IReadOnlyList<SerialMovementRow>> GetNegativeAsync(SerialNumberFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SerialMovementRow>>("api/serial-numbers/negative" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<SerialProfitRow>> GetProfitsAsync(SerialNumberFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SerialProfitRow>>("api/serial-numbers/profits" + new Query().Add(filter), ct);

    public Task RenameAsync(Guid id, RenameSerialRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/serial-numbers/{id}", ct, request);

    public Task<SerialCheckResult> CheckAsync(CancellationToken ct = default) => api.GetAsync<SerialCheckResult>("api/serial-numbers/check", ct);

    public Task<SerialCheckResult> RepairAsync(CancellationToken ct = default) => api.PostAsync<SerialCheckResult>("api/serial-numbers/repair", ct);
}
