namespace AlMamoun.Application.DatabaseBackup;

/// <summary>ما يحتاجه السيرفر وحده من خدمة النسخ الاحتياطي، ولا معنى له عند الـ client. تنفذه طبقة الـ Infrastructure.</summary>
public interface IDatabaseMaintenance
{
    /// <summary>true أثناء الاستعادة: لا يجوز تنفيذ أي طلب آخر.</summary>
    bool IsRestoring { get; }

    /// <summary>يُستدعى عند تشغيل السيرفر: يكمل تجهيز القاعدة إذا توقف البرنامج أثناء نسخ احتياطي.</summary>
    Task RecoverAsync(CancellationToken ct = default);
}
