using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class DiscountCardClient(AlMamounConnection api) : IDiscountCardService
{
    public Task<PagedResult<DiscountCardResponse>> GetListAsync(string? search = null, Guid? customerId = null, Guid? cardTypeId = null, Guid? statusId = null,
        DateTime? validOn = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<DiscountCardResponse>>("api/discount-cards" + new Query().Add("search", search).Add("customerId", customerId)
            .Add("cardTypeId", cardTypeId).Add("statusId", statusId).Add("validOn", validOn).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<DiscountCardResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<DiscountCardResponse>($"api/discount-cards/{id}", ct);

    public Task<Guid> CreateAsync(DiscountCardRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/discount-cards", ct, request);

    public Task UpdateAsync(Guid id, DiscountCardRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/discount-cards/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/discount-cards/{id}", ct);

    public Task SetLockedAsync(Guid id, bool isLocked, CancellationToken ct = default) =>
        api.PutAsync($"api/discount-cards/{id}/locked" + new Query().Add("isLocked", isLocked), ct);

    public Task<DiscountCalculation> CalculateAsync(Guid id, DiscountCalculationRequest request, CancellationToken ct = default) =>
        api.PostAsync<DiscountCalculation>($"api/discount-cards/{id}/calculate", ct, request);

    public Task<IReadOnlyList<DiscountCardTypeResponse>> GetTypesAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DiscountCardTypeResponse>>("api/discount-cards/types", ct);

    public Task<Guid> CreateTypeAsync(DiscountCardTypeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/discount-cards/types", ct, request);

    public Task UpdateTypeAsync(Guid id, DiscountCardTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/discount-cards/types/{id}", ct, request);

    public Task DeleteTypeAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/discount-cards/types/{id}", ct);

    public Task<IReadOnlyList<DiscountCardStatusResponse>> GetStatusesAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DiscountCardStatusResponse>>("api/discount-cards/statuses", ct);

    public Task<Guid> CreateStatusAsync(DiscountCardStatusRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/discount-cards/statuses", ct, request);

    public Task UpdateStatusAsync(Guid id, DiscountCardStatusRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/discount-cards/statuses/{id}", ct, request);

    public Task DeleteStatusAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/discount-cards/statuses/{id}", ct);
}
