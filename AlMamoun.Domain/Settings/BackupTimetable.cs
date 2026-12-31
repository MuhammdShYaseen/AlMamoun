namespace AlMamoun.Domain.Settings;

/// <summary>مواعيد النسخ الاحتياطي، بتوقيت السيرفر. المصدر: prcAddJob.</summary>
/// <param name="Time">أول موعد في اليوم.</param>
/// <param name="WeekDays">للأسبوعي.</param>
/// <param name="MonthDay">للشهري. اليوم الذي ليس في الشهر يصير آخر أيامه.</param>
/// <param name="EveryHours">يتكرر كل عدد من الساعات بعد Time حتى نهاية اليوم. null لمرة واحدة.</param>
/// <param name="Start">لا موعد قبل هذا اليوم.</param>
public sealed record BackupTimetable(
    BackupPeriod Period, TimeOnly Time, IReadOnlyList<DayOfWeek> WeekDays, int MonthDay, int? EveryHours, DateTime Start)
{
    /// <summary>أبعد موعد شهري يأتي خلال شهرين.</summary>
    private const int SearchDays = 63;

    public void EnsureValid()
    {
        if (Period == BackupPeriod.Weekly && WeekDays.Count == 0)
            throw new DomainException("BackupSchedule", Messages.BackupScheduleDaysRequired);
        if (Period == BackupPeriod.Monthly && MonthDay is < 1 or > 31)
            throw new DomainException("BackupSchedule", Messages.BackupScheduleMonthDay);
        if (EveryHours is < 1 or > 23)
            throw new DomainException("BackupSchedule", Messages.BackupScheduleHours);
    }

    /// <summary>أول موعد بعد هذه اللحظة.</summary>
    public DateTime NextAfter(DateTime moment)
    {
        var first = moment.Date > Start.Date ? moment.Date : Start.Date;
        for (var day = first; day <= first.AddDays(SearchDays); day = day.AddDays(1))
        {
            if (!Includes(day))
                continue;
            for (var slot = day + Time.ToTimeSpan(); slot.Date == day; slot = slot.AddHours(EveryHours ?? 24))
                if (slot > moment)
                    return slot;
        }
        throw new InvalidOperationException("The timetable has no days.");
    }

    private bool Includes(DateTime day) => Period switch
    {
        BackupPeriod.Weekly => WeekDays.Contains(day.DayOfWeek),
        BackupPeriod.Monthly => day.Day == Math.Min(MonthDay, DateTime.DaysInMonth(day.Year, day.Month)),
        _ => true
    };
}
