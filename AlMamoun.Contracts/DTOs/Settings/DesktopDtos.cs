namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DesktopScheduleRequest
{
    public string? Name { get; init; }
    /// <summary>المدة بين لوحة والتي تليها. تبدأ بالقيمة 5.</summary>
    public int? Period { get; init; }
    /// <summary>تفعيله يوقف العرض المفعّل قبله عند المستخدم نفسه.</summary>
    public bool? IsActive { get; init; }
    /// <summary>أسماء اللوحات بترتيبها. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<string>? Panels { get; init; }
}

public sealed record DesktopScheduleResponse(Guid Id, string Name, int Period, bool IsActive, IReadOnlyList<string> Panels);

/// <summary>الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record OrderAlertSettingsRequest
{
    /// <summary>عرض ما رُحّل جزء منه من مرحلته.</summary>
    public bool? PartiallyPosted { get; init; }
    /// <summary>عرض ما لم يُرحّل منه شيء من مرحلته.</summary>
    public bool? NeverPosted { get; init; }
    public decimal? CalculationIntervalDays { get; init; }
    public bool? SoundEnabled { get; init; }
    public bool? SoundForNew { get; init; }
    public bool? SoundForUpdated { get; init; }
    public decimal? SoundReminderHours { get; init; }
}

public sealed record OrderAlertSettingsResponse(
    bool PartiallyPosted, bool NeverPosted, decimal CalculationIntervalDays, bool SoundEnabled, bool SoundForNew, bool SoundForUpdated,
    decimal SoundReminderHours);
