using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Client.Services;

internal sealed class CardMovementClient(AlMamounConnection api) : ICardMovementService
{
    public Task<CardMovementsResult> MoveAccountAsync(CardMovementsRequest request, CancellationToken ct = default) =>
        api.PostAsync<CardMovementsResult>("api/card-movements/accounts", ct, request);

    public Task<CardMovementsResult> MoveMaterialAsync(CardMovementsRequest request, CancellationToken ct = default) =>
        api.PostAsync<CardMovementsResult>("api/card-movements/materials", ct, request);

    public Task<CardMovementsResult> MoveStoreAsync(CardMovementsRequest request, CancellationToken ct = default) =>
        api.PostAsync<CardMovementsResult>("api/card-movements/stores", ct, request);
}
