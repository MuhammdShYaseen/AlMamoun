namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>نوع زبون. الجدول: DistCt000</summary>
public class DistributionCustomerType : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int PossibilityItemDiscount { get; private set; }  // PossibilityItemDisc
    public bool PayTypeCashOnly { get; private set; }

    private DistributionCustomerType() { }

    public DistributionCustomerType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, string? latinName = null,
        int? possibilityItemDiscount = null, bool? payTypeCashOnly = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        PossibilityItemDiscount = possibilityItemDiscount ?? PossibilityItemDiscount;
        PayTypeCashOnly = payTypeCashOnly ?? PayTypeCashOnly;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0050", Messages.CustomerTypeInUse);
}
