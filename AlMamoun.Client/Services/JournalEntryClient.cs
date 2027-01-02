using AlMamoun.Contracts.DTOs.JournalEntries;

namespace AlMamoun.Client.Services;

internal sealed class JournalEntryClient(AlMamounConnection api) : IJournalEntryService
{
    public Task<JournalEntryResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<JournalEntryResponse>($"api/journal-entries/{id}", ct);

    public Task<IReadOnlyList<JournalEntryResponse>> GetByDocumentAsync(Guid documentId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<JournalEntryResponse>>($"api/journal-entries/by-document/{documentId}", ct);

    public Task<PagedResult<JournalEntrySummary>> GetListAsync(
        JournalEntryFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<JournalEntrySummary>>("api/journal-entries" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<SaveResult> CreateAsync(JournalEntryRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/journal-entries", ct, request);

    public Task<SaveResult> ReplaceAsync(Guid id, JournalEntryRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/journal-entries/{id}", ct, request);

    public Task UpdateNotesAsync(Guid id, EntryNotesRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/journal-entries/{id}/notes", ct, request);

    public Task<int> AssignContraAccountsAsync(Guid id, bool overwrite = false, CancellationToken ct = default) =>
        api.PostAsync<int>($"api/journal-entries/{id}/contra-accounts" + new Query().Add("overwrite", overwrite), ct);

    public Task MarkPrintedAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/journal-entries/{id}/printed", ct);

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/journal-entries/{id}/post", ct);

    public Task UnpostAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/journal-entries/{id}/unpost", ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/journal-entries/{id}", ct);
}
