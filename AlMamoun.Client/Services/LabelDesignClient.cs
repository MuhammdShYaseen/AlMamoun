using AlMamoun.Contracts.DTOs.Printing;

namespace AlMamoun.Client.Services;

internal sealed class LabelDesignClient(AlMamounConnection api) : ILabelDesignService
{
    public Task<IReadOnlyList<LabelDesignSummary>> GetListAsync(int? type = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LabelDesignSummary>>("api/label-designs" + new Query().Add("type", type), ct);

    public Task<LabelDesignDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<LabelDesignDetails>($"api/label-designs/{id}", ct);

    public Task<Guid> CreateAsync(LabelDesignRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/label-designs", ct, request);

    public Task UpdateAsync(Guid id, LabelDesignRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/label-designs/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/label-designs/{id}", ct);

    public Task<Guid> CopyAsync(Guid id, string name, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/label-designs/{id}/copy" + new Query().Add("name", name), ct);
}
