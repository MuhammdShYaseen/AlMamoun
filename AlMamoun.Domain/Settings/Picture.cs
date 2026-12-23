namespace AlMamoun.Domain.Settings;

/// <summary>صورة. الجدول: bm000</summary>
public class Picture : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    private Picture() { }

    public Picture(string name)
    {
        Name = NotBlank(name, Name, 260);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null)
    {
        Name = NotBlank(name, Name, 260);
    }
}
