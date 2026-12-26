using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>
/// نمط حسم: على مجموع الفاتورة، بقيمة واحدة أو بشرائح، أو تفصيلي على مواد ومجموعات بعينها. الجدول: DiscountTypes000
/// </summary>
/// <remarks>الأصل يعيد قيمة النمط وقيمة الشريحة والبنود معاً، ويختار بينها في شاشته. الأولويات هنا مستنتجة.</remarks>
public class DiscountType : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public int SortNumber { get; private set; }  // SortNum
    public string Name { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinName { get; private set; } = string.Empty;
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev

    /// <summary>أقل مجموع يُمنح عنده الحسم، بالعملة الأساسية.</summary>
    public decimal MinimumTotal { get; private set; }  // DonateCond
    public DateTime BeginDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;

    /// <summary>الحساب الذي يُسجّل عليه الحسم في قيد الفاتورة.</summary>
    public Guid AccountId { get; private set; }  // Account
    public DiscountKind Kind { get; private set; }  // Type
    public decimal Value { get; private set; }
    public int Security { get; private set; }

    /// <summary>الحسم على المواد المذكورة في البنود، لا على المجموع.</summary>
    public bool IsDetailed { get; private set; }  // Detailed
    public long BranchMask { get; private set; }

    private readonly List<DiscountRange> _ranges = [];
    private readonly List<DiscountTypeItem> _items = [];

    /// <summary>شرائح المجموع. الشريحة المطابقة تحل محل قيمة النمط.</summary>
    public IReadOnlyList<DiscountRange> Ranges => _ranges;

    public IReadOnlyList<DiscountTypeItem> Items => _items;

    private DiscountType() { }

    public DiscountType(string name, int number)
    {
        Name = NotBlank(name, Name, 250);
        Number = SortNumber = number;
        Security = 1;
    }

    public override string ToString() => Name;

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? sortNumber = null, string? name = null, string? latinName = null, string? abbreviation = null, string? latinAbbreviation = null,
        decimal? minimumTotal = null, DateTime? beginDate = null, DateTime? endDate = null, Guid? accountId = null)
    {
        SortNumber = sortNumber ?? SortNumber;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 250);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 250);
        MinimumTotal = minimumTotal ?? MinimumTotal;
        BeginDate = beginDate ?? BeginDate;
        EndDate = endDate ?? EndDate;
        AccountId = accountId ?? AccountId;
        Ensure(EndDate == NoDate || EndDate >= BeginDate, "PeriodOrder", Messages.PeriodEndBeforeStart);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void SetValue(DiscountKind? kind = null, decimal? value = null, bool? isDetailed = null)
    {
        Kind = kind ?? Kind;
        Value = value ?? Value;
        IsDetailed = isDetailed ?? IsDetailed;
        EnsureValue(Kind, Value);
    }

    /// <summary>يستبدل الشرائح كلها. لا تتداخل، ويجوز أن تبدأ شريحة حيث تنتهي التي قبلها.</summary>
    public void SetRanges(IReadOnlyList<DiscountRange> ranges)
    {
        var sorted = ranges.OrderBy(r => r.From).ToList();
        Ensure(sorted.All(r => r.From >= 0 && r.To > r.From) && sorted.Zip(sorted.Skip(1)).All(p => p.Second.From >= p.First.To),
            "DiscountRanges", Messages.DiscountRangesInvalid);
        _ranges.Clear();
        for (var i = 0; i < sorted.Count; i++)
            sorted[i].AttachTo(Id, i + 1);
        _ranges.AddRange(sorted);
    }

    /// <summary>يستبدل البنود كلها.</summary>
    public void SetItems(IReadOnlyList<DiscountTypeItem> items)
    {
        Ensure(items.DistinctBy(i => i.ItemId).Count() == items.Count, "DiscountItems", Messages.DiscountItemsRepeated);
        _items.Clear();
        for (var i = 0; i < items.Count; i++)
            items[i].AttachTo(Id, i + 1);
        _items.AddRange(items);
    }

    /// <summary>لماذا لا يُمنح الحسم، أو null إذا كان يُمنح.</summary>
    public DomainWarning? FindObstacle(DateTime date, decimal total) =>
        (BeginDate != NoDate && date.Date < BeginDate.Date) || (EndDate != NoDate && date.Date > EndDate.Date)
            ? new DomainWarning("DiscountDate", Id, Messages.DiscountNotInDate, Name)
            : total < MinimumTotal ? new DomainWarning("DiscountMinimum", Id, Messages.DiscountBelowMinimum, Name, MinimumTotal) : null;

    /// <summary>الحسم على مجموع الفاتورة. صفر في النمط التفصيلي. المصدر: prcGetOrderDiscount.</summary>
    public decimal OfTotal(decimal total)
    {
        if (IsDetailed)
            return 0;
        // عند الحد المشترك بين شريحتين تُؤخذ الأعلى
        var range = _ranges.Where(r => total >= r.From && total <= r.To).MaxBy(r => r.From);
        return range is null ? Amount(Kind, Value, total) : Amount(range.Kind, range.Value, total);
    }

    /// <summary>الحسم على قلم واحد في النمط التفصيلي. بند المادة يتقدم على بند مجموعتها. المصدر: fnGetDiscountMats.</summary>
    /// <param name="price">سعر وحدة القلم.</param>
    public decimal OfItem(Material material, decimal price, decimal quantity)
    {
        if (!IsDetailed)
            return 0;
        var item = _items.Find(i => i.Target == DiscountTarget.Material && i.ItemId == material.Id)
            ?? _items.Find(i => i.Target != DiscountTarget.Material && i.ItemId == material.GroupId);
        return item is null ? 0 : quantity * Amount(item.Kind, item.Value, price);
    }

    private static decimal Amount(DiscountKind kind, decimal value, decimal basis) =>
        kind == DiscountKind.Percent ? basis * value / 100 : Math.Min(value, basis);

    internal static void EnsureValue(DiscountKind kind, decimal value) =>
        Ensure(value >= 0 && (kind != DiscountKind.Percent || value <= 100), "DiscountValue", Messages.DiscountValueInvalid);
}
