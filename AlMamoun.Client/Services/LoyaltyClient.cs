using AlMamoun.Contracts.DTOs.Customers;

namespace AlMamoun.Client.Services;

internal sealed class LoyaltyClient(AlMamounConnection api) : ILoyaltyService
{
    public Task<PagedResult<LoyaltyCustomerSummary>> GetListAsync(string? search = null, Guid? customerId = null, Guid? offeredBranchId = null, Guid? cardTypeId = null, Guid? statusId = null,
        bool withoutCard = false, int? birthMonth = null, int? birthDay = null, LoyaltyDateField dateField = LoyaltyDateField.Any, DateTime? from = null,
        DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<LoyaltyCustomerSummary>>("api/loyalty-customers" + new Query().Add("search", search).Add("customerId", customerId)
            .Add("offeredBranchId", offeredBranchId).Add("cardTypeId", cardTypeId).Add("statusId", statusId).Add("withoutCard", withoutCard)
            .Add("birthMonth", birthMonth).Add("birthDay", birthDay).Add("dateField", dateField).Add("from", from).Add("to", to).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<LoyaltyCustomerDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<LoyaltyCustomerDetails>($"api/loyalty-customers/{id}", ct);

    public Task<Guid> CreateAsync(LoyaltyCustomerRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/loyalty-customers", ct, request);

    public Task UpdateAsync(Guid id, LoyaltyCustomerRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/loyalty-customers/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/loyalty-customers/{id}", ct);

    public Task<PagedResult<LoyaltyCardResponse>> GetCardsAsync(Guid? id = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<LoyaltyCardResponse>>("api/loyalty-customers/cards" + new Query().Add("id", id).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<PagedResult<LoyaltyPurchaseResponse>> GetPurchasesAsync(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<LoyaltyPurchaseResponse>>($"api/loyalty-customers/{id}/purchases" + new Query().Add("page", page).Add("pageSize", pageSize), ct);

    public Task<Guid> AddPurchaseAsync(Guid id, LoyaltyPurchaseRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/loyalty-customers/{id}/purchases", ct, request);

    public Task DeletePurchaseAsync(Guid id, Guid purchaseId, CancellationToken ct = default) =>
        api.DeleteAsync($"api/loyalty-customers/{id}/purchases/{purchaseId}", ct);

    public Task<PagedResult<LoyaltyPointsResponse>> GetPointsAsync(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<LoyaltyPointsResponse>>($"api/loyalty-customers/{id}/points" + new Query().Add("page", page).Add("pageSize", pageSize), ct);

    public Task<Guid> AddPointsAsync(Guid id, LoyaltyPointsRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/loyalty-customers/{id}/points", ct, request);

    public Task DeletePointsAsync(Guid id, Guid transactionId, CancellationToken ct = default) =>
        api.DeleteAsync($"api/loyalty-customers/{id}/points/{transactionId}", ct);
}
