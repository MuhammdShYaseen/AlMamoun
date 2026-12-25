using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// صور المواد والبطاقات. القاعدة تحفظ مسار الملف فقط، والملفات في مجلد الصور على السيرفر، فالنسخة الاحتياطية لا تشملها.
/// </summary>
public interface IPictureService
{
    /// <param name="search">جزء من المسار أو من اسم الملف.</param>
    Task<PagedResult<PictureResponse>> GetListAsync(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    Task<PictureResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>ملف الصورة نفسه.</summary>
    Task<PictureFile> GetContentAsync(Guid id, CancellationToken ct = default);

    /// <summary>يحفظ الملف في مجلد الصور ويضيف بطاقته. الأنواع المقبولة: jpg و jpeg و png و bmp و gif.</summary>
    Task<PictureResponse> CreateAsync(string fileName, Stream content, CancellationToken ct = default);

    /// <summary>يضع ملفاً آخر مكان ملف الصورة، فتتغير عند كل البطاقات التي تستعملها.</summary>
    Task<PictureResponse> ReplaceAsync(Guid id, string fileName, Stream content, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كانت الصورة مستعملة. الملف الذي ليس في مجلد الصور يبقى على القرص.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
