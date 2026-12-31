namespace AlMamoun.Contracts.DTOs.DatabaseBackup;

/// <summary>موعد نسخ احتياطي، بتوقيت السيرفر. التعديل يستبدل الموعد كله.</summary>
public sealed record BackupScheduleRequest
{
    /// <summary>يُكتب في ملاحظات كل نسخة.</summary>
    public string? Name { get; init; }
    public BackupPeriod Period { get; init; } = BackupPeriod.Daily;
    /// <summary>أول موعد في اليوم، مثل 22:30.</summary>
    public TimeOnly Time { get; init; }
    /// <summary>للأسبوعي: يوم أو أكثر.</summary>
    public IReadOnlyList<DayOfWeek>? WeekDays { get; init; }
    /// <summary>للشهري. إذا لم يكن في الشهر هذا اليوم فآخر أيامه.</summary>
    public int? MonthDay { get; init; }
    /// <summary>يتكرر كل عدد من الساعات بعد Time حتى نهاية اليوم. إذا لم يُرسل فمرة واحدة.</summary>
    public int? EveryHours { get; init; }
    /// <summary>أول يوم. إذا لم يُرسل فمن الآن.</summary>
    public DateTime? StartDate { get; init; }
    /// <summary>
    /// كم نسخة تبقى من نسخ هذا الموعد. الأقدم تُحذف بعد نجاح نسخة جديدة. صفر يُبقيها كلها.
    /// النسخ اليدوية ونسخ المواعيد الأخرى لا تُحذف أبداً.
    /// </summary>
    public int KeepCount { get; init; }
    public bool IsActive { get; init; } = true;
}

/// <param name="NextRun">null إذا كان الموعد متوقفاً. الموعد الذي فات والبرنامج متوقف يُنفّذ عند تشغيله.</param>
/// <param name="LastRun">آخر نسخة ناجحة.</param>
/// <param name="LastError">خطأ آخر محاولة، أو null إذا نجحت. تُعاد المحاولة بعد ساعة.</param>
/// <param name="Files">نسخ هذا الموعد الباقية، الأحدث أولاً.</param>
public sealed record BackupScheduleResponse(
    Guid Id, string Name, BackupPeriod Period, TimeOnly Time, IReadOnlyList<DayOfWeek> WeekDays, int? MonthDay, int? EveryHours, DateTime StartDate,
    int KeepCount, bool IsActive, DateTime? NextRun, DateTime? LastRun, string? LastError, IReadOnlyList<string> Files);
