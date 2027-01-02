using AlMamoun.Contracts.DTOs.Printing;

namespace AlMamoun.Client.Services;

internal sealed class LabelPaperClient(AlMamounConnection api) : ILabelPaperService
{
    public Task<IReadOnlyList<LabelPaperResponse>> GetListAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LabelPaperResponse>>("api/label-papers", ct);

    public Task<LabelPaperResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<LabelPaperResponse>($"api/label-papers/{id}", ct);

    public Task<Guid> CreateAsync(LabelPaperRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/label-papers", ct, request);

    public Task UpdateAsync(Guid id, LabelPaperRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/label-papers/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/label-papers/{id}", ct);
}
