namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>تصنيف زبائن. الجدول: DistCustClasses000</summary>
public class CustomerClass : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private CustomerClass() { }

    public CustomerClass(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? name = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0602", Messages.CustomerClassInUse);
}
