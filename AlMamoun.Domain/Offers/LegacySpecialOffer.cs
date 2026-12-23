namespace AlMamoun.Domain.Offers;

/// <summary>عرض خاص بصيغة الإصدارات القديمة. الجدول: sm000</summary>
public class LegacySpecialOffer : AggregateRoot
{
    public int Type { get; private set; }
    public int Number { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }  // Unity
    public decimal Price { get; private set; }
    public int Security { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public DateTime Date1 { get; private set; } = NoDate;
    public bool AddMain { get; private set; }  // bAddMain
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid GroupId { get; private set; }  // GroupGUID
    public bool IncludeGroups { get; private set; }  // bIncludeGroups
    public int PriceType { get; private set; }
    public decimal Discount { get; private set; }
    public Guid CustomerAccountId { get; private set; }  // CustAccGUID
    public Guid OfferAccountId { get; private set; }  // OfferAccGUID
    public int AllBillType { get; private set; }  // bAllBt
    public Guid IOfferAccountId { get; private set; }  // IOfferAccGUID
    public Guid MaterialConditionId { get; private set; }  // MatCondGUID
    public Guid CustomerConditionId { get; private set; }  // CustCondGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public bool Active { get; private set; }  // bActive
    public string ClassStr { get; private set; } = string.Empty;
    public string GroupStr { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }  // branchMask
    public int DiscountType { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, int? number = null, decimal? quantity = null, int? unit = null, decimal? price = null,
        int? security = null, DateTime? startDate = null, DateTime? endDate = null, string? notes = null,
        DateTime? date1 = null, bool? addMain = null, Guid? materialId = null, Guid? storeId = null,
        Guid? groupId = null, bool? includeGroups = null, int? priceType = null, decimal? discount = null,
        Guid? customerAccountId = null, Guid? offerAccountId = null, int? allBillType = null,
        Guid? iOfferAccountId = null, Guid? materialConditionId = null, Guid? customerConditionId = null,
        Guid? costCenterId = null, bool? active = null, string? classStr = null, string? groupStr = null,
        long? branchMask = null, int? discountType = null)
    {
        Type = type ?? Type;
        Number = number ?? Number;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Price = price ?? Price;
        Security = security ?? Security;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Notes = Limit(notes, Notes, 250);
        Date1 = date1 ?? Date1;
        AddMain = addMain ?? AddMain;
        MaterialId = materialId ?? MaterialId;
        StoreId = storeId ?? StoreId;
        GroupId = groupId ?? GroupId;
        IncludeGroups = includeGroups ?? IncludeGroups;
        PriceType = priceType ?? PriceType;
        Discount = discount ?? Discount;
        CustomerAccountId = customerAccountId ?? CustomerAccountId;
        OfferAccountId = offerAccountId ?? OfferAccountId;
        AllBillType = allBillType ?? AllBillType;
        IOfferAccountId = iOfferAccountId ?? IOfferAccountId;
        MaterialConditionId = materialConditionId ?? MaterialConditionId;
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
        CostCenterId = costCenterId ?? CostCenterId;
        Active = active ?? Active;
        ClassStr = Limit(classStr, ClassStr, 250);
        GroupStr = Limit(groupStr, GroupStr, 250);
        BranchMask = branchMask ?? BranchMask;
        DiscountType = discountType ?? DiscountType;
    }

    private readonly List<LegacySpecialOfferItem> _items = [];
    private readonly List<LegacySpecialOfferBillType> _billTypes = [];

    public IReadOnlyList<LegacySpecialOfferItem> Items => _items;
    public IReadOnlyList<LegacySpecialOfferBillType> BillTypes => _billTypes;

    public void AddItem(LegacySpecialOfferItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddBillType(LegacySpecialOfferBillType billType)
    {
        billType.AttachTo(Id);
        _billTypes.Add(billType);
    }

    public void RemoveBillType(Guid id) => _billTypes.RemoveAll(x => x.Id == id);

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1060", Messages.OfferInUse);
}
