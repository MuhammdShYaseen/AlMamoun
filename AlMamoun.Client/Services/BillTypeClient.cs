using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class BillTypeClient(AlMamounConnection api) : IBillTypeService
{
    public Task<IReadOnlyList<BillTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BillTypeResponse>>("api/bill-types", ct);

    public Task<BillTypeDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<BillTypeDetails>($"api/bill-types/{id}", ct);

    public Task<Guid> CreateAsync(BillTypeRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/bill-types", ct, request);

    public Task UpdateAsync(Guid id, BillTypeRequest request, CancellationToken ct = default) => api.PutAsync($"api/bill-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/bill-types/{id}", ct);
}
