namespace AlMamoun.Domain.Distribution.Discounts;

/// <summary>عرض ترويجي. الجدول: DistPromotions000</summary>
public class Promotion : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;  // FDate
    public DateTime EndDate { get; private set; } = NoDate;  // LDate
    public string Name { get; private set; } = string.Empty;
    public decimal ConditionQuantity { get; private set; }  // CondQty
    public decimal FreeQuantity { get; private set; }  // FreeQty
    public int Type { get; private set; }
    public int DiscountType { get; private set; }  // DiscType
    public int ConditionType { get; private set; }  // CondType
    public int FreeType { get; private set; }
    public bool IsActive { get; private set; }
    public bool CheckExactQuantity { get; private set; }  // ChkExactlyQty
    public int Security { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public Guid CustomerConditionId { get; private set; }  // CustCondGUID
    public long BranchMask { get; private set; }  // branchMask
    public string ImagePath { get; private set; } = string.Empty;
    public Guid MaterialConditionId { get; private set; }  // MatCondGUID
    public int ConditionUnit { get; private set; }  // CondUnity
    public int FreeUnit { get; private set; }  // FreeUnity

    private Promotion() { }

    public Promotion(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startDate = null, DateTime? endDate = null, string? name = null,
        decimal? conditionQuantity = null, decimal? freeQuantity = null, int? type = null, int? discountType = null,
        int? conditionType = null, int? freeType = null, bool? isActive = null, bool? checkExactQuantity = null,
        int? security = null, string? code = null, Guid? customerConditionId = null, long? branchMask = null,
        string? imagePath = null, Guid? materialConditionId = null, int? conditionUnit = null, int? freeUnit = null)
    {
        Number = number ?? Number;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Name = NotBlank(name, Name, 100);
        ConditionQuantity = conditionQuantity ?? ConditionQuantity;
        FreeQuantity = freeQuantity ?? FreeQuantity;
        Type = type ?? Type;
        DiscountType = discountType ?? DiscountType;
        ConditionType = conditionType ?? ConditionType;
        FreeType = freeType ?? FreeType;
        IsActive = isActive ?? IsActive;
        CheckExactQuantity = checkExactQuantity ?? CheckExactQuantity;
        Security = security ?? Security;
        Code = Limit(code, Code, 100);
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
        BranchMask = branchMask ?? BranchMask;
        ImagePath = Limit(imagePath, ImagePath, 1000);
        MaterialConditionId = materialConditionId ?? MaterialConditionId;
        ConditionUnit = conditionUnit ?? ConditionUnit;
        FreeUnit = freeUnit ?? FreeUnit;
    }

    private readonly List<PromotionItem> _items = [];
    private readonly List<PromotionBudget> _budgets = [];
    private readonly List<PromotionCustomerType> _customerTypes = [];

    public IReadOnlyList<PromotionItem> Items => _items;
    public IReadOnlyList<PromotionBudget> Budgets => _budgets;
    public IReadOnlyList<PromotionCustomerType> CustomerTypes => _customerTypes;

    public void AddItem(PromotionItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddBudget(PromotionBudget budget)
    {
        budget.AttachTo(Id, _budgets.Count == 0 ? 1 : _budgets.Max(x => x.Number) + 1);
        _budgets.Add(budget);
    }

    public void RemoveBudget(Guid id) => _budgets.RemoveAll(x => x.Id == id);

    public void AddCustomerType(PromotionCustomerType customerType)
    {
        customerType.AttachTo(Id);
        _customerTypes.Add(customerType);
    }

    public void RemoveCustomerType(Guid id) => _customerTypes.RemoveAll(x => x.Id == id);
}
