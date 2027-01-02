using AlMamoun.Contracts.DTOs.Offers;

namespace AlMamoun.Client.Services;

internal sealed class OfferContractClient(AlMamounConnection api) : IOfferContractService
{
    public Task<IReadOnlyList<ConditionalDiscountRow>> GetDiscountsAsync(
        DateTime from, DateTime to, Guid? accountId = null, Guid? customerId = null, Guid? branchId = null, bool byMonth = false,
        CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ConditionalDiscountRow>>("api/offer-contracts/discounts" + new Query().Add("from", from).Add("to", to)
            .Add("accountId", accountId).Add("customerId", customerId).Add("branchId", branchId).Add("byMonth", byMonth), ct);

    public Task<IReadOnlyList<OfferPeriodResponse>> GetPeriodsAsync(int? year = null, Guid? branchId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OfferPeriodResponse>>("api/offer-contracts/periods" + new Query().Add("year", year).Add("branchId", branchId), ct);

    public Task<OfferPeriodResponse> CalculatePeriodAsync(OfferPeriodRequest request, CancellationToken ct = default) =>
        api.PostAsync<OfferPeriodResponse>("api/offer-contracts/periods", ct, request);

    public Task<IReadOnlyList<OfferPeriodResponse>> CloseYearAsync(int year, Guid? branchId = null, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<OfferPeriodResponse>>($"api/offer-contracts/years/{Query.Escape(year)}" + new Query().Add("branchId", branchId), ct);

    public Task DeletePeriodAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/offer-contracts/periods/{id}", ct);
}
