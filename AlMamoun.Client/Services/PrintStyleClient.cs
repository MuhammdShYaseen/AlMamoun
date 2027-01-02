using AlMamoun.Contracts.DTOs.Printing;

namespace AlMamoun.Client.Services;

internal sealed class PrintStyleClient(AlMamounConnection api) : IPrintStyleService
{
    public Task<IReadOnlyList<PrintStyleSummary>> GetListAsync(Guid? userId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PrintStyleSummary>>("api/print-styles" + new Query().Add("userId", userId), ct);

    public Task<IReadOnlyList<PrintStyleOwner>> GetOwnersAsync(string name, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PrintStyleOwner>>("api/print-styles/owners" + new Query().Add("name", name), ct);

    public Task<PrintStyleDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<PrintStyleDetails>($"api/print-styles/{id}", ct);

    public Task<Guid> CreateAsync(PrintStyleRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/print-styles", ct, request);

    public Task UpdateAsync(Guid id, PrintStyleRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/print-styles/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/print-styles/{id}", ct);

    public Task<int> DeleteAllAsync(CancellationToken ct = default) => api.DeleteAsync<int>("api/print-styles", ct);

    public Task<int> CopyToStylesAsync(Guid id, Guid? targetId = null, CancellationToken ct = default) =>
        api.PostAsync<int>($"api/print-styles/{id}/copy-to-styles" + new Query().Add("targetId", targetId), ct);

    public Task<int> CopyToUsersAsync(Guid id, PrintStyleCopyRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>($"api/print-styles/{id}/copy-to-users", ct, request);
}
