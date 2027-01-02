using AlMamoun.Contracts.DTOs.Branches;

namespace AlMamoun.Client.Services;

internal sealed class DepartmentClient(AlMamounConnection api) : IDepartmentService
{
    public Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(Guid? branchId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DepartmentResponse>>("api/departments" + new Query().Add("branchId", branchId), ct);

    public Task<DepartmentDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<DepartmentDetails>($"api/departments/{id}", ct);

    public Task<Guid> CreateAsync(DepartmentRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/departments", ct, request);

    public Task UpdateAsync(Guid id, DepartmentRequest request, CancellationToken ct = default) => api.PutAsync($"api/departments/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/departments/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/departments/{id}", ct);
}
