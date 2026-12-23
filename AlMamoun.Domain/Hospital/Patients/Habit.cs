namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>عادة صحية. الجدول: hosHabits000</summary>
public class Habit : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;

    private Habit() { }

    public Habit(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, string? latinName = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 100);
        LatinName = Limit(latinName, LatinName, 100);
    }
}
