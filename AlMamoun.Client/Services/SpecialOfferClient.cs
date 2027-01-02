using AlMamoun.Contracts.DTOs.Offers;

namespace AlMamoun.Client.Services;

internal sealed class SpecialOfferClient(AlMamounConnection api) : ISpecialOfferService
{
    public Task<PagedResult<SpecialOfferSummary>> GetListAsync(
        string? search = null, SpecialOfferKind? kind = null, Guid? materialId = null, Guid? accountId = null, Guid? costCenterId = null,
        bool? isRunning = null, bool? isUsed = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<SpecialOfferSummary>>("api/special-offers" + new Query().Add("search", search).Add("kind", kind).Add("materialId", materialId)
            .Add("accountId", accountId).Add("costCenterId", costCenterId).Add("isRunning", isRunning).Add("isUsed", isUsed).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<SpecialOfferDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<SpecialOfferDetails>($"api/special-offers/{id}", ct);

    public Task<Guid> CreateAsync(SpecialOfferRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/special-offers", ct, request);

    public Task UpdateAsync(Guid id, SpecialOfferRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/special-offers/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/special-offers/{id}", ct);

    public Task<IReadOnlyList<OfferProposal>> ProposeAsync(OfferProposalRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<OfferProposal>>("api/special-offers/proposals", ct, request);

    public Task<IReadOnlyList<OfferUsageRow>> GetUsageAsync(
        DateTime? from = null, DateTime? to = null, SpecialOfferKind? kind = null, Guid? offerId = null, Guid? accountId = null, Guid? customerId = null,
        Guid? customerConditionId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OfferUsageRow>>("api/special-offers/usage" + new Query().Add("from", from).Add("to", to).Add("kind", kind)
            .Add("offerId", offerId).Add("accountId", accountId).Add("customerId", customerId).Add("customerConditionId", customerConditionId), ct);

    public Task<IReadOnlyList<OfferTotalRow>> GetTotalsAsync(
        DateTime? from = null, DateTime? to = null, SpecialOfferKind? kind = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OfferTotalRow>>("api/special-offers/totals" + new Query().Add("from", from).Add("to", to).Add("kind", kind), ct);

    public Task<int> UpgradeOldAsync(CancellationToken ct = default) => api.PostAsync<int>("api/special-offers/upgrade-old", ct);
}
