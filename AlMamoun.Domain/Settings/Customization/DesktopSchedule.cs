namespace AlMamoun.Domain.Settings.Customization;

/// <summary>عرض دوري للوحات على سطح المكتب عند مستخدم. الجدول: DesktopSchedule000</summary>
public class DesktopSchedule : AggregateRoot
{
    private const int DefaultPeriod = 5;

    public Guid UserId { get; private set; }  // UserGuid
    public string Name { get; private set; } = string.Empty;

    /// <summary>المدة بين لوحة والتي تليها.</summary>
    public int Period { get; private set; } = DefaultPeriod;

    public bool IsActive { get; private set; }

    private readonly List<DesktopSchedulePanel> _panels = [];

    public IReadOnlyList<DesktopSchedulePanel> Panels => _panels;

    private DesktopSchedule() { }

    public DesktopSchedule(Guid userId, string name)
    {
        UserId = userId;
        Name = NotBlank(name, Name, 200);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, int? period = null, bool? isActive = null)
    {
        Ensure(period is null or > 0, "NotPositive", Messages.ValueNotPositive, nameof(period));
        Name = NotBlank(name, Name, 200);
        Period = period ?? Period;
        IsActive = isActive ?? IsActive;
    }

    /// <summary>يستبدل اللوحات كلها بترتيبها الممرَّر.</summary>
    public void SetPanels(IEnumerable<string> names)
    {
        var panels = names.Select((name, i) => new DesktopSchedulePanel(Id, i + 1, name)).ToList();
        _panels.Clear();
        _panels.AddRange(panels);
    }
}
