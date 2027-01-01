using AlMamoun.Contracts.DTOs.Import;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>استيراد البطاقات والفواتير من ملف نصي. الملف كله عملية واحدة.</summary>
public interface IImportService
{
    Task<IReadOnlyList<ImportColumnInfo>> GetColumnsAsync(ImportKind kind, CancellationToken ct = default);
    Task<ImportReport> ImportCustomersAsync(Stream file, CustomerImportRequest request, CancellationToken ct = default);
    Task<ImportReport> ImportAccountsAsync(Stream file, AccountImportRequest request, CancellationToken ct = default);
    Task<ImportReport> ImportMaterialsAsync(Stream file, MaterialImportRequest request, CancellationToken ct = default);
    Task<ImportReport> ImportBillsAsync(Stream file, BillImportRequest request, CancellationToken ct = default);
}
