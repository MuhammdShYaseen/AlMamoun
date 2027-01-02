using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Client.Services;

internal sealed class LinkedFileClient(AlMamounConnection api) : ILinkedFileService
{
    public Task<IReadOnlyList<FileDatabaseResponse>> GetDatabasesAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<FileDatabaseResponse>>("api/linked-files/databases", ct);

    public Task<IReadOnlyList<LinkedFileResponse>> GetListAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LinkedFileResponse>>("api/linked-files", ct);

    public Task<LinkedFileResponse> LinkAsync(LinkedFileRequest request, CancellationToken ct = default) =>
        api.PostAsync<LinkedFileResponse>("api/linked-files", ct, request);

    public Task UpdateAsync(int id, LinkedFileRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/linked-files/{Query.Escape(id)}", ct, request);

    public Task UnlinkAsync(int id, CancellationToken ct = default) => api.DeleteAsync($"api/linked-files/{Query.Escape(id)}", ct);

    public Task<IReadOnlyList<LinkedCardResponse>> GetMissingCardsAsync(int id, LinkedCardKind kind, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LinkedCardResponse>>($"api/linked-files/{Query.Escape(id)}/missing-cards" + new Query().Add("kind", kind), ct);

    public Task<TransferCardsResult> TransferCardsAsync(int id, TransferCardsRequest request, CancellationToken ct = default) =>
        api.PostAsync<TransferCardsResult>($"api/linked-files/{Query.Escape(id)}/transfer-cards", ct, request);

    public Task<IReadOnlyList<LinkedTypeResponse>> GetTypesAsync(int id, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<LinkedTypeResponse>>($"api/linked-files/{Query.Escape(id)}/types", ct);

    public Task<BranchFileResult> CreateBranchFileAsync(BranchFileRequest request, CancellationToken ct = default) =>
        api.PostAsync<BranchFileResult>("api/linked-files/branch-file", ct, request);
}
