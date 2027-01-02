using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class DiscountTypeClient(AlMamounConnection api) : IDiscountTypeService
{
    public Task<IReadOnlyList<DiscountTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DiscountTypeResponse>>("api/discount-types", ct);

    public Task<DiscountTypeDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<DiscountTypeDetails>($"api/discount-types/{id}", ct);

    public Task<Guid> CreateAsync(DiscountTypeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/discount-types", ct, request);

    public Task UpdateAsync(Guid id, DiscountTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/discount-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/discount-types/{id}", ct);

    public Task<DiscountCalculation> CalculateAsync(Guid id, DiscountCalculationRequest request, CancellationToken ct = default) =>
        api.PostAsync<DiscountCalculation>($"api/discount-types/{id}/calculate", ct, request);
}
