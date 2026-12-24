namespace AlMamoun.Domain.Offers;

/// <summary>عرض خاص. الجدول: SpecialOffers000</summary>
public class SpecialOffer : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Type { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public bool IsAllBillTypes { get; private set; }
    public Guid CustomerConditionId { get; private set; }  // CustCondGUID
    public bool IsActive { get; private set; }
    public string Class { get; private set; } = string.Empty;
    public string Group { get; private set; } = string.Empty;
    public int ItemsCondition { get; private set; }
    public int OfferedItemsCondition { get; private set; }
    public decimal Quantity { get; private set; }
    public int Unit { get; private set; }
    public Guid ItemsAccount { get; private set; }
    public Guid ItemsDiscountAccount { get; private set; }
    public Guid OfferedItemsAccount { get; private set; }
    public Guid OfferedItemsDiscountAccount { get; private set; }
    public long BranchMask { get; private set; }
    public bool IsApplicableToCombine { get; private set; }

    private SpecialOffer() { }

    public SpecialOffer(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, string? latinName = null, int? type = null,
        DateTime? startDate = null, DateTime? endDate = null, Guid? accountId = null, Guid? costCenterId = null,
        bool? isAllBillTypes = null, Guid? customerConditionId = null, bool? isActive = null, string? @class = null,
        string? group = null, int? itemsCondition = null, int? offeredItemsCondition = null, decimal? quantity = null,
        int? unit = null, Guid? itemsAccount = null, Guid? itemsDiscountAccount = null,
        Guid? offeredItemsAccount = null, Guid? offeredItemsDiscountAccount = null, long? branchMask = null,
        bool? isApplicableToCombine = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Type = type ?? Type;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        AccountId = accountId ?? AccountId;
        CostCenterId = costCenterId ?? CostCenterId;
        IsAllBillTypes = isAllBillTypes ?? IsAllBillTypes;
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
        IsActive = isActive ?? IsActive;
        Class = Limit(@class, Class, 250);
        Group = Limit(group, Group, 250);
        ItemsCondition = itemsCondition ?? ItemsCondition;
        OfferedItemsCondition = offeredItemsCondition ?? OfferedItemsCondition;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        ItemsAccount = itemsAccount ?? ItemsAccount;
        ItemsDiscountAccount = itemsDiscountAccount ?? ItemsDiscountAccount;
        OfferedItemsAccount = offeredItemsAccount ?? OfferedItemsAccount;
        OfferedItemsDiscountAccount = offeredItemsDiscountAccount ?? OfferedItemsDiscountAccount;
        BranchMask = branchMask ?? BranchMask;
        IsApplicableToCombine = isApplicableToCombine ?? IsApplicableToCombine;
    }

    private readonly List<SpecialOfferItem> _items = [];
    private readonly List<SpecialOfferGift> _gifts = [];
    private readonly List<SpecialOfferBillType> _billTypes = [];
    private readonly List<SpecialOfferConditionalDiscount> _conditionalDiscounts = [];

    public IReadOnlyList<SpecialOfferItem> Items => _items;
    public IReadOnlyList<SpecialOfferGift> Gifts => _gifts;
    public IReadOnlyList<SpecialOfferBillType> BillTypes => _billTypes;
    public IReadOnlyList<SpecialOfferConditionalDiscount> ConditionalDiscounts => _conditionalDiscounts;

    public void AddItem(SpecialOfferItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddGift(SpecialOfferGift gift)
    {
        gift.AttachTo(Id, _gifts.Count == 0 ? 1 : _gifts.Max(x => x.Number) + 1);
        _gifts.Add(gift);
    }

    public void RemoveGift(Guid id) => _gifts.RemoveAll(x => x.Id == id);

    public void AddBillType(SpecialOfferBillType billType)
    {
        billType.AttachTo(Id);
        _billTypes.Add(billType);
    }

    public void RemoveBillType(Guid id) => _billTypes.RemoveAll(x => x.Id == id);

    public void AddConditionalDiscount(SpecialOfferConditionalDiscount conditionalDiscount)
    {
        conditionalDiscount.AttachTo(Id, _conditionalDiscounts.Count == 0 ? 1 : _conditionalDiscounts.Max(x => x.Number) + 1);
        _conditionalDiscounts.Add(conditionalDiscount);
    }

    public void RemoveConditionalDiscount(Guid id) => _conditionalDiscounts.RemoveAll(x => x.Id == id);
}
