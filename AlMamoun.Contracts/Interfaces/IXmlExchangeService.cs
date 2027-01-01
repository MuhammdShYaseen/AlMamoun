using AlMamoun.Contracts.DTOs.Exchange;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>نقل الفواتير والسندات والقيود والأوراق والبطاقات بين ملفين بـ XML. الصيغة هي صيغة البرنامج الأصلي، فيقرأ كل منهما ملف الآخر.</summary>
public interface IXmlExchangeService
{
    Task<XmlExportFile> ExportAsync(XmlExportRequest request, CancellationToken ct = default);

    /// <summary>ما في الملف والأنماط التي يلزم ربطها، قبل استيراده.</summary>
    Task<XmlFileInfo> InspectAsync(Stream file, CancellationToken ct = default);

    /// <summary>الملف كله عملية واحدة: إذا فشل شيء لا يُحفظ شيء.</summary>
    Task<XmlImportReport> ImportAsync(Stream file, XmlImportRequest request, CancellationToken ct = default);
}
