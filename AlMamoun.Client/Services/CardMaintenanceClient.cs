using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Client.Services;

internal sealed class CardMaintenanceClient(AlMamounConnection api) : ICardMaintenanceService
{
    public Task<IReadOnlyList<CodeChange>> PreviewAccountCodesAsync(AccountCodesRequest request, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CodeChange>>("api/card-maintenance/account-codes" + new Query().Add(request), ct);

    public Task<IReadOnlyList<CodeChange>> ChangeAccountCodesAsync(AccountCodesRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<CodeChange>>("api/card-maintenance/account-codes", ct, request);

    public Task<IReadOnlyList<CodeChange>> PreviewMaterialCodesAsync(MaterialCodesRequest request, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CodeChange>>("api/card-maintenance/material-codes" + new Query().Add(request), ct);

    public Task<IReadOnlyList<CodeChange>> ChangeMaterialCodesAsync(MaterialCodesRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<CodeChange>>("api/card-maintenance/material-codes", ct, request);

    public Task<IReadOnlyList<UnusedCard>> GetUnusedAsync(UnusedCardsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<UnusedCard>>("api/card-maintenance/unused-cards" + new Query().Add(filter), ct);

    public Task<DeleteUnusedCardsResult> DeleteUnusedAsync(DeleteUnusedCardsRequest request, CancellationToken ct = default) =>
        api.PostAsync<DeleteUnusedCardsResult>("api/card-maintenance/unused-cards/delete", ct, request);
}
