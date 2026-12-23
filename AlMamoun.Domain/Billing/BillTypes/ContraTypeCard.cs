namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>بطاقة الأنماط المقابلة. الجدول: ContraTypes000</summary>
public class ContraTypeCard : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    private ContraTypeCard() { }

    public ContraTypeCard(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null)
    {
        Name = NotBlank(name, Name, 250);
    }
}
