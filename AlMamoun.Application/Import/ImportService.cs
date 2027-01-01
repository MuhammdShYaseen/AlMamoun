using AlMamoun.Contracts.DTOs.Import;

namespace AlMamoun.Application.Import;

/// <summary>استيراد البطاقات والفواتير من ملف نصي.</summary>
public sealed class ImportService(
    CustomerImporter customers, AccountImporter accounts, MaterialImporter materials, BillImporter bills) : IImportService
{
    public Task<IReadOnlyList<ImportColumnInfo>> GetColumnsAsync(ImportKind kind, CancellationToken ct = default) => Task.FromResult(ImportColumns.Of(kind));

    public Task<ImportReport> ImportCustomersAsync(Stream file, CustomerImportRequest request, CancellationToken ct = default) => customers.ImportAsync(file, request, ct);

    public Task<ImportReport> ImportAccountsAsync(Stream file, AccountImportRequest request, CancellationToken ct = default) => accounts.ImportAsync(file, request, ct);

    public Task<ImportReport> ImportMaterialsAsync(Stream file, MaterialImportRequest request, CancellationToken ct = default) => materials.ImportAsync(file, request, ct);

    public Task<ImportReport> ImportBillsAsync(Stream file, BillImportRequest request, CancellationToken ct = default) => bills.ImportAsync(file, request, ct);
}
