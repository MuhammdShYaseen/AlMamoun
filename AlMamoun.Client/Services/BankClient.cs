using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Client.Services;

internal sealed class BankClient(AlMamounConnection api) : IBankService
{
    public Task<IReadOnlyList<BankResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BankResponse>>("api/banks", ct);

    public Task<BankResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<BankResponse>($"api/banks/{id}", ct);

    public Task<Guid> CreateAsync(BankRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/banks", ct, request);

    public Task UpdateAsync(Guid id, BankRequest request, CancellationToken ct = default) => api.PutAsync($"api/banks/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/banks/{id}", ct);
}
