using AlMamoun.Contracts.DTOs.Exchange;

namespace AlMamoun.Application.Exchange;

/// <summary>نقل البيانات بين ملفين بـ XML.</summary>
public sealed class XmlExchangeService(XmlExporter exporter, XmlImporter importer) : IXmlExchangeService
{
    public Task<XmlExportFile> ExportAsync(XmlExportRequest request, CancellationToken ct = default) => exporter.ExportAsync(request, ct);

    public Task<XmlFileInfo> InspectAsync(Stream file, CancellationToken ct = default) => importer.InspectAsync(file, ct);

    public Task<XmlImportReport> ImportAsync(Stream file, XmlImportRequest request, CancellationToken ct = default) => importer.ImportAsync(file, request, ct);
}
