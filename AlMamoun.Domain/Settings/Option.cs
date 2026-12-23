namespace AlMamoun.Domain.Settings;

/// <summary>خيار من خيارات الملف. الجدول: op000</summary>
public class Option : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string PreviousValue { get; private set; } = string.Empty;  // PrevValue
    public string Computer { get; private set; } = string.Empty;
    public DateTime Time { get; private set; } = NoDate;
    public int Type { get; private set; }
    public Guid OwnerId { get; private set; }  // OwnerGUID
    public Guid UserId { get; private set; }  // UserGUID

    private Option() { }

    public Option(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? value = null, string? previousValue = null, string? computer = null,
        DateTime? time = null, int? type = null, Guid? ownerId = null, Guid? userId = null)
    {
        Name = NotBlank(name, Name, 250);
        Value = Limit(value, Value, 2000);
        PreviousValue = Limit(previousValue, PreviousValue, 2000);
        Computer = Limit(computer, Computer, 250);
        Time = time ?? Time;
        Type = type ?? Type;
        OwnerId = ownerId ?? OwnerId;
        UserId = userId ?? UserId;
    }
}
