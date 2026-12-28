namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>بند تُجمع فيه الحسابات في القوائم المالية، مثل: الأصول الثابتة. الجدول: BalSheet000</summary>
public class BalanceSheetSection : AggregateRoot
{
    public int Number { get; private set; }
    /// <summary>رقم مجموعة البند، وبه تُرتّب البنود في قائمة المركز المالي.</summary>
    public int Group { get; private set; }  // Parent
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public bool IsCash { get; private set; }

    private BalanceSheetSection() { }

    public BalanceSheetSection(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? group = null, string? name = null, string? latinName = null, bool? isCash = null)
    {
        Number = number ?? Number;
        Group = group ?? Group;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        IsCash = isCash ?? IsCash;
    }

    // المصدر: FnCanDeleteBalSheet
    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "InUse", Messages.CardInUse, this);
}
