namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>نمط بطاقة حسم: أي حسم تعطيه البطاقة، وشروط منحها ونقاطها. الجدول: DiscountTypesCard000</summary>
/// <remarks>شروط المنح والمدة والنقاط لا يقرؤها أي إجراء في الأصل، فتُحفظ ولا يُبنى عليها حساب هنا.</remarks>
public class DiscountCardType : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;

    /// <summary>المشتريات التي تُمنح عندها البطاقة، بعملة البطاقة.</summary>
    public decimal MinimumPurchases { get; private set; }  // DonateCond
    public int Period { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid DiscountTypeId { get; private set; }  // DiscType
    public int Security { get; private set; }
    public long BranchMask { get; private set; }
    public bool UsesPoints { get; private set; }  // UsePoint
    public decimal CollectPoint { get; private set; }
    public decimal SpendPoint { get; private set; }
    public decimal IsFinishedDate { get; private set; }

    private DiscountCardType() { }

    public DiscountCardType(string name, Guid discountTypeId, int number)
    {
        Name = NotBlank(name, Name, 100);
        DiscountTypeId = NotEmpty(discountTypeId);
        Number = number;
        Security = 1;
    }

    public override string ToString() => Name;

    public void SetBranches(long mask) => BranchMask = mask;

    public void SetCurrency(Guid currencyId, decimal rate)
    {
        CurrencyId = currencyId;
        CurrencyRate = rate;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, Guid? discountTypeId = null, decimal? minimumPurchases = null, int? period = null, bool? usesPoints = null,
        decimal? collectPoint = null, decimal? spendPoint = null, bool? hasEndDate = null)
    {
        Name = NotBlank(name, Name, 100);
        DiscountTypeId = NotEmpty(discountTypeId ?? DiscountTypeId);
        MinimumPurchases = minimumPurchases ?? MinimumPurchases;
        Period = period ?? Period;
        UsesPoints = usesPoints ?? UsesPoints;
        CollectPoint = collectPoint ?? CollectPoint;
        SpendPoint = spendPoint ?? SpendPoint;
        IsFinishedDate = hasEndDate is { } flag ? (flag ? 1 : 0) : IsFinishedDate;
    }
}
