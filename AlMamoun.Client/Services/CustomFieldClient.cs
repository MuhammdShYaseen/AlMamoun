using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class CustomFieldClient(AlMamounConnection api) : ICustomFieldService
{
    public Task<IReadOnlyList<CustomFieldGroupResponse>> GetGroupsAsync(CustomFieldTarget? target = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CustomFieldGroupResponse>>("api/custom-fields/groups" + new Query().Add("target", target), ct);

    public Task<CustomFieldGroupResponse> GetGroupAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<CustomFieldGroupResponse>($"api/custom-fields/groups/{id}", ct);

    public Task<Guid> CreateGroupAsync(CustomFieldGroupRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/custom-fields/groups", ct, request);

    public Task UpdateGroupAsync(Guid id, CustomFieldGroupRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/custom-fields/groups/{id}", ct, request);

    public Task DeleteGroupAsync(Guid id, bool withValues = false, CancellationToken ct = default) =>
        api.DeleteAsync($"api/custom-fields/groups/{id}" + new Query().Add("withValues", withValues), ct);

    public Task<Guid> AddFieldAsync(Guid groupId, CustomFieldRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/custom-fields/groups/{groupId}/fields", ct, request);

    public Task UpdateFieldAsync(Guid id, CustomFieldRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/custom-fields/fields/{id}", ct, request);

    public Task DeleteFieldAsync(Guid id, bool withValues = false, CancellationToken ct = default) =>
        api.DeleteAsync($"api/custom-fields/fields/{id}" + new Query().Add("withValues", withValues), ct);
}
