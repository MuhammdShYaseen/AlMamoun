using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class AssemblyBillTypeClient(AlMamounConnection api) : IAssemblyBillTypeService
{
    public Task<IReadOnlyList<AssemblyBillTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AssemblyBillTypeResponse>>("api/assembly-bill-types", ct);

    public Task<AssemblyBillTypeDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<AssemblyBillTypeDetails>($"api/assembly-bill-types/{id}", ct);

    public Task<Guid> CreateAsync(AssemblyBillTypeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/assembly-bill-types", ct, request);

    public Task UpdateAsync(Guid id, AssemblyBillTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/assembly-bill-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/assembly-bill-types/{id}", ct);
}
