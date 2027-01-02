using AlMamoun.Contracts.DTOs.Allotments;

namespace AlMamoun.Client.Services;

internal sealed class AllotmentClient(AlMamounConnection api) : IAllotmentService
{
    public Task<IReadOnlyList<AllotmentSummary>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AllotmentSummary>>("api/allotments", ct);

    public Task<AllotmentDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<AllotmentDetails>($"api/allotments/{id}", ct);

    public Task<Guid> CreateAsync(AllotmentRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/allotments", ct, request);

    public Task UpdateAsync(Guid id, AllotmentRequest request, CancellationToken ct = default) => api.PutAsync($"api/allotments/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/allotments/{id}", ct);

    public Task<IReadOnlyList<AllotmentMonthResult>> GenerateEntriesAsync(Guid id, AllotmentEntriesRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<AllotmentMonthResult>>($"api/allotments/{id}/entries", ct, request);

    public Task<int> DeleteEntriesAsync(Guid id, DateTime? month = null, CancellationToken ct = default) =>
        api.DeleteAsync<int>($"api/allotments/{id}/entries" + new Query().Add("month", month), ct);
}
