using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class MaterialListReportClient(AlMamounConnection api) : IMaterialListReportService
{
    public Task<IReadOnlyList<MaterialTreeRow>> GetTreeAsync(Guid? groupId = null, bool withMaterials = true, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialTreeRow>>("api/material-lists/tree" + new Query().Add("groupId", groupId).Add("withMaterials", withMaterials), ct);

    public Task<IReadOnlyList<NewMaterialRow>> GetNewAsync(DateTime from, DateTime to, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<NewMaterialRow>>("api/material-lists/new" + new Query().Add("from", from).Add("to", to), ct);

    public Task<IReadOnlyList<AssembledMaterialRow>> GetAssembledAsync(Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AssembledMaterialRow>>("api/material-lists/assembled" + new Query().Add("materialId", materialId).Add("groupId", groupId)
            .Add("conditionId", conditionId), ct);

    public Task<IReadOnlyList<AlternativeMaterialsRow>> GetAlternativesAsync(Guid? materialId = null, bool byQuantity = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AlternativeMaterialsRow>>("api/material-lists/alternatives" + new Query().Add("materialId", materialId)
            .Add("byQuantity", byQuantity), ct);
}
