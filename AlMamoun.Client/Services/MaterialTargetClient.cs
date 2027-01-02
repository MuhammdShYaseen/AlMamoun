using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Client.Services;

internal sealed class MaterialTargetClient(AlMamounConnection api) : IMaterialTargetService
{
    public Task<IReadOnlyList<MaterialTargetResponse>> GetListAsync(
        Guid? periodId = null, Guid? storeId = null, Guid? materialId = null, Guid? groupId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialTargetResponse>>("api/material-targets" + new Query().Add("periodId", periodId).Add("storeId", storeId)
            .Add("materialId", materialId).Add("groupId", groupId), ct);

    public Task SetAsync(IReadOnlyList<MaterialTargetRequest> targets, CancellationToken ct = default) =>
        api.PutAsync("api/material-targets", ct, targets);
}
