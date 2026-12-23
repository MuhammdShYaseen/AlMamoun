namespace AlMamoun.Application.DatabaseBackup;

/// <summary>
/// النسخ الاحتياطي والاستعادة. الملف نسخة SQL Server كاملة (.dat) يقرؤها البرنامجان،
/// واسمه: السيرفر_القاعدة_التاريخ_الوقت_____الإصدار.
/// تنفذه طبقة الـ Infrastructure.
/// </summary>
public interface IBackupService
{
    /// <summary>true أثناء الاستعادة: لا يجوز تنفيذ أي طلب آخر.</summary>
    bool IsRestoring { get; }

    /// <summary>النسخ المحفوظة، الأحدث أولاً.</summary>
    Task<IReadOnlyList<BackupInfo>> GetListAsync(CancellationToken ct = default);

    Task<BackupInfo> CreateAsync(string? notes, CancellationToken ct = default);

    /// <summary>يحفظ ملف نسخة قادماً من جهاز آخر في مجلد النسخ، بعد التأكد من أنه نسخة صالحة.</summary>
    Task<BackupInfo> ImportAsync(string fileName, Stream content, CancellationToken ct = default);

    /// <summary>يستبدل القاعدة الحالية بالنسخة. إذا فشلت الاستعادة تبقى القاعدة الحالية كما هي.</summary>
    Task<RestoreResult> RestoreAsync(string fileName, bool backupFirst, CancellationToken ct = default);

    /// <summary>المسار الكامل للملف، لتنزيله.</summary>
    string GetPath(string fileName);

    void Delete(string fileName);

    /// <summary>
    /// يكتب كل البيانات كملف SQL ينقلها إلى قاعدة على سيرفر أقدم، لأن SQL Server لا يستعيد نسخة من إصدار أحدث منه.
    /// </summary>
    Task WriteDataScriptAsync(Stream destination, CancellationToken ct = default);

    /// <summary>يُستدعى عند تشغيل الـ API: يكمل تجهيز القاعدة إذا توقف البرنامج أثناء نسخ احتياطي.</summary>
    Task RecoverAsync(CancellationToken ct = default);
}
