namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>حالة زبون. الجدول: DistCustStates000</summary>
public class CustomerState : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private CustomerState() { }

    public CustomerState(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? name = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
    }
}
