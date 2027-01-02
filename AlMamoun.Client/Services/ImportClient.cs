using AlMamoun.Contracts.DTOs.Import;

namespace AlMamoun.Client.Services;

internal sealed class ImportClient(AlMamounConnection api) : IImportService
{
    public Task<IReadOnlyList<ImportColumnInfo>> GetColumnsAsync(ImportKind kind, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ImportColumnInfo>>("api/imports/columns" + new Query().Add("kind", kind), ct);

    public Task<ImportReport> ImportCustomersAsync(Stream file, CustomerImportRequest request, CancellationToken ct = default) =>
        api.UploadAsync<ImportReport>(HttpMethod.Post, "api/imports/customers", ct, file, request: request);

    public Task<ImportReport> ImportAccountsAsync(Stream file, AccountImportRequest request, CancellationToken ct = default) =>
        api.UploadAsync<ImportReport>(HttpMethod.Post, "api/imports/accounts", ct, file, request: request);

    public Task<ImportReport> ImportMaterialsAsync(Stream file, MaterialImportRequest request, CancellationToken ct = default) =>
        api.UploadAsync<ImportReport>(HttpMethod.Post, "api/imports/materials", ct, file, request: request);

    public Task<ImportReport> ImportBillsAsync(Stream file, BillImportRequest request, CancellationToken ct = default) =>
        api.UploadAsync<ImportReport>(HttpMethod.Post, "api/imports/bills", ct, file, request: request);
}
