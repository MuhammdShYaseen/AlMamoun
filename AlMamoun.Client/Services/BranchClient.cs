using AlMamoun.Contracts.DTOs.Branches;

namespace AlMamoun.Client.Services;

internal sealed class BranchClient(AlMamounConnection api) : IBranchService
{
    public Task<IReadOnlyList<BranchResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BranchResponse>>("api/branches", ct);

    public Task<BranchDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<BranchDetails>($"api/branches/{id}", ct);

    public Task<Guid> CreateAsync(BranchRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/branches", ct, request);

    public Task UpdateAsync(Guid id, BranchRequest request, CancellationToken ct = default) => api.PutAsync($"api/branches/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/branches/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/branches/{id}", ct);

    public Task<PagedResult<BranchCardResponse>> GetCardsAsync(
        Guid id, BranchCardKind kind, bool? linked = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<BranchCardResponse>>($"api/branches/{id}/cards/{Query.Escape(kind)}" + new Query().Add("linked", linked).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task UpdateCardsAsync(Guid id, BranchCardsRequest request, CancellationToken ct = default) =>
        api.PostAsync($"api/branches/{id}/cards", ct, request);

    public Task<IReadOnlyList<Guid>> GetCardBranchesAsync(BranchCardKind kind, Guid cardId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<Guid>>($"api/branches/of/{Query.Escape(kind)}/{cardId}", ct);

    public Task SetCardBranchesAsync(BranchCardKind kind, Guid cardId, IReadOnlyList<Guid> branchIds, CancellationToken ct = default) =>
        api.PutAsync($"api/branches/of/{Query.Escape(kind)}/{cardId}", ct, branchIds);

    public Task<int> RepairAsync(CancellationToken ct = default) => api.PostAsync<int>("api/branches/repair", ct);
}
