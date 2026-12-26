namespace AlMamoun.Domain.Settings.Customization;

/// <summary>إعدادات لوحة الطلبيات المتأخرة عند مستخدم. الجدول: OrdersDelaysPanelCustomization000. المصدر: CalculateOrdersDelays.</summary>
public class OrderAlertSettings : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID

    /// <summary>تعرض ما رُحّل جزء منه من مرحلته.</summary>
    public bool PartiallyPosted { get; private set; }

    /// <summary>تعرض ما لم يُرحّل منه شيء من مرحلته.</summary>
    public bool NeverPosted { get; private set; }  // NeverPostedFrom

    public decimal CalculationIntervalDays { get; private set; }  // DelayCalcIntervalInDays
    public bool SoundEnabled { get; private set; }  // SoundAlertsEnabled
    public bool SoundForNew { get; private set; }  // SoundAlertForNew
    public bool SoundForUpdated { get; private set; }  // SoundAlertForUpdated
    public decimal SoundReminderHours { get; private set; }  // SoundReminderIntervalHours

    private OrderAlertSettings() { }

    public OrderAlertSettings(Guid userId)
    {
        UserId = userId;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        bool? partiallyPosted = null, bool? neverPosted = null, decimal? calculationIntervalDays = null,
        bool? soundEnabled = null, bool? soundForNew = null, bool? soundForUpdated = null, decimal? soundReminderHours = null)
    {
        Ensure(calculationIntervalDays is null or >= 0, "Negative", Messages.ValueNegative, nameof(calculationIntervalDays));
        Ensure(soundReminderHours is null or >= 0, "Negative", Messages.ValueNegative, nameof(soundReminderHours));
        PartiallyPosted = partiallyPosted ?? PartiallyPosted;
        NeverPosted = neverPosted ?? NeverPosted;
        CalculationIntervalDays = calculationIntervalDays ?? CalculationIntervalDays;
        SoundEnabled = soundEnabled ?? SoundEnabled;
        SoundForNew = soundForNew ?? SoundForNew;
        SoundForUpdated = soundForUpdated ?? SoundForUpdated;
        SoundReminderHours = soundReminderHours ?? SoundReminderHours;
    }
}
