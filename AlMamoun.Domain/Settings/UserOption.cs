namespace AlMamoun.Domain.Settings;

/// <summary>خيار مستخدم. الجدول: UserOP000</summary>
public class UserOption : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserID
    public string Name { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;

    private UserOption() { }

    public UserOption(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? userId = null, string? name = null, string? value = null)
    {
        UserId = userId ?? UserId;
        Name = NotBlank(name, Name, 250);
        Value = Limit(value, Value, 250);
    }
}
