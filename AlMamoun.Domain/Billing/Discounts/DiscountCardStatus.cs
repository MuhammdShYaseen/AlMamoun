namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>حالة بطاقات الحسم. الجدول: DiscountCardStatus000</summary>
public class DiscountCardStatus : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;
    public int State { get; private set; }
    public int Security { get; private set; }
    public long BranchMask { get; private set; }

    private DiscountCardStatus() { }

    public DiscountCardStatus(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, int? state = null, int? security = null, long? branchMask = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        State = state ?? State;
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
    }
}
