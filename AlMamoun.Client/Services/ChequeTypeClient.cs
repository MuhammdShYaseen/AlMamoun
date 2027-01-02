using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Client.Services;

internal sealed class ChequeTypeClient(AlMamounConnection api) : IChequeTypeService
{
    public Task<IReadOnlyList<ChequeTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ChequeTypeResponse>>("api/cheque-types", ct);

    public Task<ChequeTypeDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<ChequeTypeDetails>($"api/cheque-types/{id}", ct);

    public Task<Guid> CreateAsync(ChequeTypeRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/cheque-types", ct, request);

    public Task UpdateAsync(Guid id, ChequeTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/cheque-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/cheque-types/{id}", ct);
}
