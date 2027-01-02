using AlMamoun.Contracts.DTOs.Exchange;

namespace AlMamoun.Client.Services;

internal sealed class XmlExchangeClient(AlMamounConnection api) : IXmlExchangeService
{
    public async Task<XmlExportFile> ExportAsync(XmlExportRequest request, CancellationToken ct = default)
    {
        var (fileName, content) = await api.DownloadAsync(HttpMethod.Post, "api/xml-exchange/export", ct, request).ConfigureAwait(false);
        return new XmlExportFile(fileName, content);
    }

    public Task<XmlFileInfo> InspectAsync(Stream file, CancellationToken ct = default) =>
        api.UploadAsync<XmlFileInfo>(HttpMethod.Post, "api/xml-exchange/inspect", ct, file);

    public Task<XmlImportReport> ImportAsync(Stream file, XmlImportRequest request, CancellationToken ct = default) =>
        api.UploadAsync<XmlImportReport>(HttpMethod.Post, "api/xml-exchange/import", ct, file, request: request);
}
