namespace AlMamoun.Domain.Orders;

/// <summary>وثيقة من وثائق الطلبيات. الجدول: ORDOC000</summary>
public class OrderDocument : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Security { get; private set; }

    private OrderDocument() { }

    public OrderDocument(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? latinName = null, int? security = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Security = security ?? Security;
    }
}
