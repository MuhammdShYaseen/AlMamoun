using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Offers;

/// <summary>عرض خاص. الجدول: SpecialOffers000</summary>
public class SpecialOffer : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public SpecialOfferKind Kind { get; private set; }  // Type
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;

    /// <summary>العرض لزبائن هذا الحساب وما تحته.</summary>
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public bool IsAllBillTypes { get; private set; }
    public Guid CustomerConditionId { get; private set; }  // CustCondGUID
    public bool IsActive { get; private set; }
    public string Class { get; private set; } = string.Empty;
    public string Group { get; private set; } = string.Empty;
    public OfferItemsCondition ItemsCondition { get; private set; }
    public OfferGiftsCondition GiftsCondition { get; private set; }  // OfferedItemsCondition

    /// <summary>الكمية المجموعة من كل البنود، إذا كان الشرط على المجموع.</summary>
    public decimal Quantity { get; private set; }
    public OfferUnit Unit { get; private set; }

    /// <summary>حساب المبيعات لأقلام العرض، بدل حساب المادة أو النمط.</summary>
    public Guid ItemsAccount { get; private set; }
    public Guid ItemsDiscountAccount { get; private set; }
    public Guid GiftsAccount { get; private set; }  // OfferedItemsAccount
    public Guid GiftsDiscountAccount { get; private set; }  // OfferedItemsDiscountAccount
    public long BranchMask { get; private set; }

    /// <summary>أقلام العقد يجوز أن تدخل في عرض آخر أيضاً.</summary>
    public bool IsApplicableToCombine { get; private set; }

    private readonly List<SpecialOfferItem> _items = [];
    private readonly List<SpecialOfferGift> _gifts = [];
    private readonly List<SpecialOfferBillType> _billTypes = [];
    private readonly List<SpecialOfferConditionalDiscount> _conditionalDiscounts = [];
    private readonly List<SpecialOfferPeriodBudget> _budgets = [];

    public IReadOnlyList<SpecialOfferItem> Items => _items;
    public IReadOnlyList<SpecialOfferGift> Gifts => _gifts;
    public IReadOnlyList<SpecialOfferBillType> BillTypes => _billTypes;
    public IReadOnlyList<SpecialOfferConditionalDiscount> ConditionalDiscounts => _conditionalDiscounts;
    public IReadOnlyList<SpecialOfferPeriodBudget> Budgets => _budgets;

    private SpecialOffer() { }

    public SpecialOffer(string name, SpecialOfferKind kind, int number)
    {
        Name = NotBlank(name, Name, 250);
        Kind = kind;
        Number = number;
        Code = number.ToString();
        IsActive = IsAllBillTypes = true;
        Unit = OfferUnit.First;
    }

    public override string ToString() => Name;

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, Guid? accountId = null, Guid? costCenterId = null,
        Guid? customerConditionId = null, bool? isActive = null, string? @class = null, string? group = null, OfferItemsCondition? itemsCondition = null,
        OfferGiftsCondition? giftsCondition = null, decimal? quantity = null, OfferUnit? unit = null, bool? isApplicableToCombine = null)
    {
        Code = NotBlank(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        AccountId = accountId ?? AccountId;
        CostCenterId = costCenterId ?? CostCenterId;
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
        IsActive = isActive ?? IsActive;
        Class = Limit(@class, Class, 250);
        Group = Limit(group, Group, 250);
        ItemsCondition = itemsCondition ?? ItemsCondition;
        GiftsCondition = giftsCondition ?? GiftsCondition;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        IsApplicableToCombine = isApplicableToCombine ?? IsApplicableToCombine;
    }

    public void SetAccounts(Guid? items = null, Guid? itemsDiscount = null, Guid? gifts = null, Guid? giftsDiscount = null)
    {
        ItemsAccount = items ?? ItemsAccount;
        ItemsDiscountAccount = itemsDiscount ?? ItemsDiscountAccount;
        GiftsAccount = gifts ?? GiftsAccount;
        GiftsDiscountAccount = giftsDiscount ?? GiftsDiscountAccount;
    }

    /// <summary>مدة العرض. لا تخرج منها تواريخ الفواتير التي استعملته. المصدر: prcSO_CanEditBillDate.</summary>
    /// <param name="usedOn">تواريخ استعماله.</param>
    public void SetPeriod(DateTime? start, DateTime? end, IReadOnlyCollection<DateTime> usedOn)
    {
        StartDate = start?.Date ?? StartDate;
        EndDate = end?.Date ?? EndDate;
        Ensure(EndDate >= StartDate, "PeriodOrder", Messages.PeriodEndBeforeStart);
        if (usedOn.Count > 0)
            Ensure(usedOn.All(Covers), "OfferDates", Messages.OfferDatesUsed, Name, usedOn.Min().ToString("yyyy-MM-dd"), usedOn.Max().ToString("yyyy-MM-dd"));
    }

    /// <summary>هل التاريخ ضمن مدة العرض؟ عرض الميزانية تحدده فتراته لا مدته.</summary>
    public bool Covers(DateTime date) =>
        Kind == SpecialOfferKind.PeriodBudget || (date.Date >= StartDate.Date && date.Date <= EndDate.Date);

    // ── البنود ───────────────────────────────────────────────────────────────
    // القائمة الجديدة تحل محل السابقة. البند الذي يبقى يُمرَّر هو نفسه، لأن أقلام الفواتير تشير إلى معرّفه

    public void SetItems(IReadOnlyList<SpecialOfferItem> items) => Replace(_items, items, (x, number) => x.AttachTo(Id, number));

    public void SetGifts(IReadOnlyList<SpecialOfferGift> gifts) => Replace(_gifts, gifts, (x, number) => x.AttachTo(Id, number));

    public void SetConditionalDiscounts(IReadOnlyList<SpecialOfferConditionalDiscount> discounts) =>
        Replace(_conditionalDiscounts, discounts, (x, number) => x.AttachTo(Id, number));

    public void SetBudgets(IReadOnlyList<SpecialOfferPeriodBudget> budgets)
    {
        Ensure(budgets.DistinctBy(b => b.PeriodId).Count() == budgets.Count, "OfferPeriods", Messages.OfferPeriodsRepeated);
        Replace(_budgets, budgets, (x, number) => x.AttachTo(Id, number));
    }

    /// <param name="billTypeIds">القائمة الفارغة تعني كل الأنماط.</param>
    public void SetBillTypes(IReadOnlyCollection<Guid> billTypeIds)
    {
        IsAllBillTypes = billTypeIds.Count == 0;
        _billTypes.RemoveAll(t => !billTypeIds.Contains(t.BillTypeId));
        foreach (var id in billTypeIds.Where(id => _billTypes.All(t => t.BillTypeId != id)).Distinct().ToList())
        {
            var billType = new SpecialOfferBillType(id);
            billType.AttachTo(Id);
            _billTypes.Add(billType);
        }
    }

    public bool IsFor(Guid billTypeId) => IsAllBillTypes || _billTypes.Exists(t => t.BillTypeId == billTypeId);

    private static void Replace<T>(List<T> list, IReadOnlyList<T> items, Action<T, int> attach)
    {
        list.Clear();
        for (var i = 0; i < items.Count; i++)
            attach(items[i], i + 1);
        list.AddRange(items);
    }

    /// <summary>كل ما يلزم نوع العرض، بعد اكتمال تعديله.</summary>
    public void EnsureComplete()
    {
        var isMulti = Kind == SpecialOfferKind.MultiItem;
        var needsGifts = isMulti || Kind == SpecialOfferKind.Gift;
        Ensure(Kind == SpecialOfferKind.PeriodBudget || (StartDate != NoDate && EndDate != NoDate), "OfferDates", Messages.OfferDatesRequired, Name);
        Ensure(Kind switch
        {
            SpecialOfferKind.PeriodBudget => _budgets.Count > 0,
            SpecialOfferKind.Contract => _items.Count > 0 || _conditionalDiscounts.Count > 0,
            _ => _items.Count > 0 && (_gifts.Count > 0 || !needsGifts)
        }, "OfferIncomplete", Messages.OfferIncomplete, Name);

        var byTotal = isMulti && ItemsCondition == OfferItemsCondition.Total;
        Ensure(!byTotal || Quantity > 0, "OfferQuantity", Messages.OfferQuantityInvalid);
        Ensure(_items.All(i => i.Quantity > 0 || byTotal || (Kind == SpecialOfferKind.Contract && i.Quantity == 0)) && _gifts.All(g => g.Quantity > 0),
            "OfferQuantity", Messages.OfferQuantityInvalid);
        // المادة الفارغة في هدايا العرض البسيط تعني المادة المشتراة نفسها
        Ensure(_gifts.All(g => g.ItemId != Guid.Empty || Kind == SpecialOfferKind.Gift)
            && (Kind != SpecialOfferKind.Gift || _gifts.All(g => g.ItemType == OfferItemType.Material)), "OfferGift", Messages.OfferGiftNeedsMaterial);
        Ensure(_items.All(i => i.DiscountKind is OfferDiscountKind.Percent or OfferDiscountKind.Amount || isMulti)
            && _gifts.All(g => g.DiscountKind is OfferDiscountKind.Percent or OfferDiscountKind.Amount), "OfferDiscount", Messages.OfferDiscountKindInvalid);
        Ensure(_items.All(i => i.DiscountKind != OfferDiscountKind.PercentOfGift || _gifts.Exists(g => g.Id == i.GiftId)),
            "OfferGift", Messages.OfferGiftMissing);
    }

    /// <summary>كم مرة تحقق العرض في فاتورة، من أقلامها المرتبطة به. المصدر: PrcTotalSpecialOfferReport.</summary>
    /// <param name="lines">بند العرض، ومادة القلم، وكميته بالوحدة الأولى.</param>
    public int CountOf(IReadOnlyList<(Guid LineId, Material Material, decimal Quantity)> lines)
    {
        switch (Kind)
        {
            case SpecialOfferKind.Contract:
                return 1;
            case SpecialOfferKind.PeriodBudget:
                return lines.Count;
            case SpecialOfferKind.MultiItem when ItemsCondition == OfferItemsCondition.Total:
                return Whole(Quantity == 0 ? 0 : lines.Where(l => _items.Exists(i => i.Id == l.LineId)).Sum(l => l.Quantity / Unit.FactorOf(l.Material)) / Quantity);
            case SpecialOfferKind.MultiItem:
                // كل بند تكرر بعدد مرات العرض نفسه، فيكفي واحد منها
                return _items.Count == 0 ? 0 : Whole(TimesOf(_items.MinBy(i => i.Number)!).Sum());
            default:
                return _items.Sum(i => TimesOf(i).Sum(Whole));
        }

        IEnumerable<decimal> TimesOf(SpecialOfferItem item) => lines.Where(l => l.LineId == item.Id && item.Quantity != 0).Select(l => l.Quantity / item.RequiredOf(l.Material));

        static int Whole(decimal times) => (int)decimal.Floor(times + Tolerance.Quantity);
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1060", Messages.OfferInUse);

    // ── العروض القديمة ───────────────────────────────────────────────────────

    /// <summary>ينقل عرضاً من الصيغة القديمة، بمعرّفه ومعرّفات هداياه، حتى لا يُنقل مرتين. المصدر: prcSO_UpgradeFromOldSystem.</summary>
    public static SpecialOffer FromLegacy(LegacySpecialOffer old)
    {
        var offer = new SpecialOffer
        {
            Number = old.Number, Code = old.Number.ToString(), Name = old.Notes, Kind = (SpecialOfferKind)(old.Type - 1), StartDate = old.StartDate,
            EndDate = old.EndDate, AccountId = old.CustomerAccountId, CostCenterId = old.CostCenterId, IsAllBillTypes = old.AllBillType != 0,
            CustomerConditionId = old.CustomerConditionId, IsActive = old.Active, Class = old.ClassStr, Group = old.GroupStr,
            ItemsAccount = old.OfferAccountId, GiftsAccount = old.IOfferAccountId, BranchMask = old.BranchMask
        };
        offer.UseId(old.Id);
        offer.SetItems([SpecialOfferItem.FromLegacy(old)]);
        offer.SetGifts([.. old.Items.OrderBy(i => i.Item).Select(SpecialOfferGift.FromLegacy)]);
        foreach (var type in old.BillTypes)
        {
            var billType = SpecialOfferBillType.FromLegacy(type);
            billType.AttachTo(offer.Id);
            offer._billTypes.Add(billType);
        }
        return offer;
    }

    /// <summary>بند العرض الجديد الذي يقابل قلم فاتورة كان يشير إلى العرض القديم كله.</summary>
    /// <param name="isOfferedItem">القلم من الهدايا، لا من المواد المشتراة.</param>
    public Guid? FindLineFor(Guid materialId, bool isOfferedItem) =>
        !isOfferedItem
            ? _items[0].Id
            : (_gifts.Find(g => g.ItemId == materialId) ?? _gifts.Find(g => g.ItemId == Guid.Empty))?.Id;
}
