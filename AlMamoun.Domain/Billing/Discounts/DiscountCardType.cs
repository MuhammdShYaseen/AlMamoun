namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>نمط بطاقة حسم. الجدول: DiscountTypesCard000</summary>
public class DiscountCardType : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;
    public decimal DonateCondition { get; private set; }  // DonateCond
    public int Period { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid DiscountType { get; private set; }  // DiscType
    public int Security { get; private set; }
    public long BranchMask { get; private set; }
    public int UsePoint { get; private set; }
    public decimal CollectPoint { get; private set; }
    public decimal SpendPoint { get; private set; }
    public decimal IsFinishedDate { get; private set; }

    private DiscountCardType() { }

    public DiscountCardType(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, decimal? donateCondition = null, int? period = null,
        Guid? currencyId = null, decimal? currencyRate = null, Guid? discountType = null, int? security = null,
        long? branchMask = null, int? usePoint = null, decimal? collectPoint = null, decimal? spendPoint = null,
        decimal? isFinishedDate = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 100);
        DonateCondition = donateCondition ?? DonateCondition;
        Period = period ?? Period;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        DiscountType = discountType ?? DiscountType;
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
        UsePoint = usePoint ?? UsePoint;
        CollectPoint = collectPoint ?? CollectPoint;
        SpendPoint = spendPoint ?? SpendPoint;
        IsFinishedDate = isFinishedDate ?? IsFinishedDate;
    }

    private readonly List<DiscountCardTypeItem> _items = [];

    public IReadOnlyList<DiscountCardTypeItem> Items => _items;

    public void AddItem(DiscountCardTypeItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
