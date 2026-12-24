namespace AlMamoun.Domain.PointOfSale.Offers;

/// <summary>عرض خاص لنقاط البيع. الجدول: SpecialOffer000</summary>
public class PosSpecialOffer : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;
    public Guid CustomersAccountId { get; private set; }  // CustomersAccountID
    public Guid AccountId { get; private set; }  // AccountID
    public Guid MaterialAccountId { get; private set; }  // MatAccountID
    public Guid DiscountAccountId { get; private set; }  // DiscountAccountID
    public int DivDiscount { get; private set; }
    public int Type { get; private set; }
    public int Condition { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public decimal Discount { get; private set; }
    public int Security { get; private set; }
    public int Active { get; private set; }
    public int DiscountType { get; private set; }
    public long BranchMask { get; private set; }
    public Guid CustomerConditionId { get; private set; }  // CustCondID

    private PosSpecialOffer() { }

    public PosSpecialOffer(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, Guid? customersAccountId = null, Guid? accountId = null,
        Guid? materialAccountId = null, Guid? discountAccountId = null, int? divDiscount = null, int? type = null,
        int? condition = null, decimal? quantity = null, DateTime? startDate = null, DateTime? endDate = null,
        decimal? discount = null, int? security = null, int? active = null, int? discountType = null,
        long? branchMask = null, Guid? customerConditionId = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        CustomersAccountId = customersAccountId ?? CustomersAccountId;
        AccountId = accountId ?? AccountId;
        MaterialAccountId = materialAccountId ?? MaterialAccountId;
        DiscountAccountId = discountAccountId ?? DiscountAccountId;
        DivDiscount = divDiscount ?? DivDiscount;
        Type = type ?? Type;
        Condition = condition ?? Condition;
        Quantity = quantity ?? Quantity;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Discount = discount ?? Discount;
        Security = security ?? Security;
        Active = active ?? Active;
        DiscountType = discountType ?? DiscountType;
        BranchMask = branchMask ?? BranchMask;
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
    }

    private readonly List<PosSpecialOfferItem> _items = [];
    private readonly List<PosOfferedItem> _offeredItems = [];

    public IReadOnlyList<PosSpecialOfferItem> Items => _items;
    public IReadOnlyList<PosOfferedItem> OfferedItems => _offeredItems;

    public void AddItem(PosSpecialOfferItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddOfferedItem(PosOfferedItem offeredItem)
    {
        offeredItem.AttachTo(Id, _offeredItems.Count == 0 ? 1 : _offeredItems.Max(x => x.Number) + 1);
        _offeredItems.Add(offeredItem);
    }

    public void RemoveOfferedItem(Guid id) => _offeredItems.RemoveAll(x => x.Id == id);
}
