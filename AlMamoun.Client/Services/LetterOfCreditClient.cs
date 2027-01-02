using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class LetterOfCreditClient(AlMamounConnection api) : ILetterOfCreditService
{
    public Task<IReadOnlyList<LetterOfCreditTypeResponse>> GetTypesAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LetterOfCreditTypeResponse>>("api/letters-of-credit/types", ct);

    public Task<Guid> CreateTypeAsync(LetterOfCreditTypeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/letters-of-credit/types", ct, request);

    public Task UpdateTypeAsync(Guid id, LetterOfCreditTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/letters-of-credit/types/{id}", ct, request);

    public Task DeleteTypeAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/letters-of-credit/types/{id}", ct);

    public Task<LetterOfCreditBillDetails> GetBillAsync(Guid billId, CancellationToken ct = default) =>
        api.GetAsync<LetterOfCreditBillDetails>($"api/letters-of-credit/bills/{billId}", ct);

    public Task<SaveResult> SetBillCostsAsync(Guid billId, IReadOnlyList<LetterOfCreditCostInput> costs, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/letters-of-credit/bills/{billId}", ct, costs);

    public Task<SaveResult> RemoveBillCostsAsync(Guid billId, CancellationToken ct = default) =>
        api.DeleteAsync<SaveResult>($"api/letters-of-credit/bills/{billId}", ct);
}
