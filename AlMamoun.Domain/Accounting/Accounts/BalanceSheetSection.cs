namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>بند في قائمة المركز المالي. الجدول: BalSheet000</summary>
public class BalanceSheetSection : AggregateRoot
{
    public int Number { get; private set; }
    public int Parent { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public bool IsCash { get; private set; }

    private BalanceSheetSection() { }

    public BalanceSheetSection(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? parent = null, string? name = null, string? latinName = null, bool? isCash = null)
    {
        Number = number ?? Number;
        Parent = parent ?? Parent;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        IsCash = isCash ?? IsCash;
    }
}
