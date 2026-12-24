namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>نمط حسم. الجدول: DiscountTypes000</summary>
public class DiscountType : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public int SortNumber { get; private set; }  // SortNum
    public string Name { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinName { get; private set; } = string.Empty;
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public decimal DonateCondition { get; private set; }  // DonateCond
    public DateTime BeginDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid Account { get; private set; }
    public int Type { get; private set; }
    public decimal Value { get; private set; }
    public int Security { get; private set; }
    public int Detailed { get; private set; }
    public long BranchMask { get; private set; }

    private DiscountType() { }

    public DiscountType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? sortNumber = null, string? name = null, string? abbreviation = null,
        string? latinName = null, string? latinAbbreviation = null, decimal? donateCondition = null,
        DateTime? beginDate = null, DateTime? endDate = null, Guid? account = null, int? type = null,
        decimal? value = null, int? security = null, int? detailed = null, long? branchMask = null)
    {
        Number = number ?? Number;
        SortNumber = sortNumber ?? SortNumber;
        Name = NotBlank(name, Name, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 250);
        LatinName = Limit(latinName, LatinName, 250);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 250);
        DonateCondition = donateCondition ?? DonateCondition;
        BeginDate = beginDate ?? BeginDate;
        EndDate = endDate ?? EndDate;
        Account = account ?? Account;
        Type = type ?? Type;
        Value = value ?? Value;
        Security = security ?? Security;
        Detailed = detailed ?? Detailed;
        BranchMask = branchMask ?? BranchMask;
    }
}
