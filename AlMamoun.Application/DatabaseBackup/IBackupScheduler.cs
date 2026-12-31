namespace AlMamoun.Application.DatabaseBackup;

/// <summary>تنفيذ مواعيد النسخ. تستدعيه خدمة تعمل في الخلفية.</summary>
public interface IBackupScheduler
{
    /// <summary>ينفّذ كل موعد حان وقته. عدة مواعيد فائتة تُنفّذ مرة واحدة. الخطأ يُسجّل مع الموعد ولا يُرمى.</summary>
    Task RunDueAsync(DateTime now, CancellationToken ct = default);
}
