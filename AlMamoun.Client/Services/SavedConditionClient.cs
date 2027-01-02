using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class SavedConditionClient(AlMamounConnection api) : ISavedConditionService
{
    public Task<IReadOnlyList<SavedConditionResponse>> GetAllAsync(SavedConditionKind? kind = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SavedConditionResponse>>("api/saved-conditions" + new Query().Add("kind", kind), ct);

    public Task<SavedConditionDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<SavedConditionDetails>($"api/saved-conditions/{id}", ct);

    public Task<Guid> CreateAsync(SavedConditionRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/saved-conditions", ct, request);

    public Task UpdateAsync(Guid id, SavedConditionRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/saved-conditions/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/saved-conditions/{id}", ct);
}
