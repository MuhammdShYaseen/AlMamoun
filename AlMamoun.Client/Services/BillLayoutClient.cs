using AlMamoun.Contracts.DTOs.Printing;

namespace AlMamoun.Client.Services;

internal sealed class BillLayoutClient(AlMamounConnection api) : IBillLayoutService
{
    public Task<IReadOnlyList<BillLayoutSummary>> GetListAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BillLayoutSummary>>("api/bill-layouts", ct);

    public Task<BillLayoutDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<BillLayoutDetails>($"api/bill-layouts/{id}", ct);

    public Task<Guid> CreateAsync(BillLayoutRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/bill-layouts", ct, request);

    public Task UpdateAsync(Guid id, BillLayoutRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/bill-layouts/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/bill-layouts/{id}", ct);

    public Task<BillPrintOptionResponse> GetOptionAsync(Guid billTypeId, CancellationToken ct = default) =>
        api.GetAsync<BillPrintOptionResponse>($"api/bill-layouts/options/{billTypeId}", ct);

    public Task SetOptionAsync(Guid billTypeId, BillPrintOptionRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/bill-layouts/options/{billTypeId}", ct, request);

    public Task ClearOptionAsync(Guid billTypeId, CancellationToken ct = default) => api.DeleteAsync($"api/bill-layouts/options/{billTypeId}", ct);
}
