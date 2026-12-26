namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>حالة بطاقات الحسم، مثل فعالة أو ضائعة. الجدول: DiscountCardStatus000</summary>
public class DiscountCardStatus : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;

    /// <summary>رقم تعطيه شاشة البرنامج الأصلي معناه، ولا يقرؤه أي إجراء، فيُحفظ كما هو.</summary>
    public int State { get; private set; }
    public int Security { get; private set; }
    public long BranchMask { get; private set; }

    private DiscountCardStatus() { }

    public DiscountCardStatus(string name, int number)
    {
        Name = NotBlank(name, Name, 250);
        Number = number;
        Security = 1;
    }

    public override string ToString() => Name;

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, int? state = null)
    {
        Name = NotBlank(name, Name, 250);
        State = state ?? State;
    }
}
