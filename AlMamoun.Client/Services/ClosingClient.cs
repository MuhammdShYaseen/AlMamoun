using AlMamoun.Contracts.DTOs.Closing;

namespace AlMamoun.Client.Services;

internal sealed class ClosingClient(AlMamounConnection api) : IClosingService
{
    public Task<ClosingCheck> CheckAsync(DateTime stopDate, CancellationToken ct = default) =>
        api.GetAsync<ClosingCheck>("api/closing/check" + new Query().Add("stopDate", stopDate), ct);

    public Task<PostEntriesResult> PostEntriesAsync(PostEntriesRequest request, CancellationToken ct = default) =>
        api.PostAsync<PostEntriesResult>("api/closing/post-entries", ct, request);

    public Task<ClosingPreview> PreviewEntryAsync(ClosingEntryRequest request, CancellationToken ct = default) =>
        api.PostAsync<ClosingPreview>("api/closing/entries/preview", ct, request);

    public Task<SaveResult> CreateEntryAsync(ClosingEntryRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/closing/entries", ct, request);
}
