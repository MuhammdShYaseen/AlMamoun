using AlMamoun.Contracts.DTOs.Exchange;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>
/// نقل الفواتير والسندات والقيود والأوراق والبطاقات بين ملفين بـ XML. الصيغة هي صيغة البرنامج الأصلي، فيقرأ كل منهما ملف الآخر.
/// الترتيب: export في الأول، ثم inspect وimport مع preview=true في الثاني، ثم import.
/// </summary>
[ApiController, Screen]
[Route("api/xml-exchange")]
public sealed class XmlExchangeController(IXmlExchangeService service) : ControllerBase
{
    /// <summary>ينزّل الملف. يحفظه المتصفح في مجلد التنزيلات أو حيث يختار المستخدم.</summary>
    [HttpPost("export"), Screen(PermissionSubject.XmlExport)]
    public async Task<IActionResult> Export(XmlExportRequest request, CancellationToken ct)
    {
        var file = await service.ExportAsync(request, ct);
        return File(file.Content, file.FileName.EndsWith(".zip", StringComparison.Ordinal) ? "application/zip" : "application/xml", file.FileName);
    }

    /// <summary>ما في الملف، والأنماط التي يلزم ربطها. يقبل xml وzip.</summary>
    [HttpPost("inspect"), Screen(PermissionSubject.XmlImport), DisableRequestSizeLimit]
    public async Task<XmlFileInfo> Inspect(IFormFile file, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        return await service.InspectAsync(content, ct);
    }

    /// <summary>الأنماط المختلفة الأسماء: types[0].fileTypeId وtypes[0].typeId... خذ نسخة احتياطية قبله.</summary>
    [HttpPost("import"), Screen(PermissionSubject.XmlImport), DisableRequestSizeLimit]
    public async Task<XmlImportReport> Import(IFormFile file, [FromForm] XmlImportRequest request, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        return await service.ImportAsync(content, request, ct);
    }
}
