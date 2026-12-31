using AlMamoun.Contracts.DTOs.DatabaseBackup;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// النسخ الاحتياطي والاستعادة. الملف نسخة SQL Server كاملة (.dat) يقرؤها البرنامجان،
/// واسمه: السيرفر_القاعدة_التاريخ_الوقت_____الإصدار.
/// </summary>
public interface IBackupService
{
    /// <summary>النسخ المحفوظة على السيرفر، الأحدث أولاً.</summary>
    Task<IReadOnlyList<BackupInfo>> GetListAsync(CancellationToken ct = default);

    /// <summary>إنشاء نسخة احتياطية كاملة.</summary>
    Task<BackupInfo> CreateAsync(BackupRequest request, CancellationToken ct = default);

    /// <summary>يحفظ ملف نسخة قادماً من جهاز آخر في مجلد النسخ، بعد التأكد من أنه نسخة صالحة. لا يستعيدها.</summary>
    Task<BackupInfo> ImportAsync(string fileName, Stream content, CancellationToken ct = default);

    /// <summary>يستبدل القاعدة الحالية بالنسخة. إذا فشلت الاستعادة تبقى القاعدة الحالية كما هي.</summary>
    Task<RestoreResult> RestoreAsync(string fileName, RestoreRequest request, CancellationToken ct = default);

    /// <summary>محتوى ملف النسخة. على المستدعي إغلاق الـ Stream.</summary>
    Task<Stream> DownloadAsync(string fileName, CancellationToken ct = default);

    /// <summary>حذف ملف نسخة. لا يُحذف آلياً إلا ما زاد من نسخ موعد مجدول حُدد له عدد.</summary>
    Task DeleteAsync(string fileName, CancellationToken ct = default);

    /// <summary>
    /// كل البيانات كملف SQL ينقلها إلى قاعدة على سيرفر أقدم، لأن SQL Server لا يستعيد نسخة من إصدار أحدث منه.
    /// على المستدعي إغلاق الـ Stream.
    /// </summary>
    Task<Stream> GetDataScriptAsync(CancellationToken ct = default);
}
