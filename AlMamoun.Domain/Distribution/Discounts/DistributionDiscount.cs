namespace AlMamoun.Domain.Distribution.Discounts;

/// <summary>حسم توزيع. الجدول: DistDisc000</summary>
public class DistributionDiscount : CardEntity
{
    public int GivingType { get; private set; }
    public int CalculationType { get; private set; }  // CalcType
    public decimal Percent { get; private set; }
    public decimal Value { get; private set; }
    public decimal ConditionValue { get; private set; }  // CondValue
    public Guid AccountId { get; private set; }  // AccountGUID
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid MaterialId { get; private set; }  // MatGuid
    public int OneTime { get; private set; }
    public int ChangeValue { get; private set; }  // ChangeVal
    public decimal ConditionValueTo { get; private set; }  // CondValueTo
    public Guid GroupId { get; private set; }  // GroupGuid
    public Guid MaterialTemplateId { get; private set; }  // MatTemplateGuid
    public Guid CustomerConditionId { get; private set; }  // CustCondGUID
    public long BranchMask { get; private set; }  // branchMask
    public bool DiscountForItems { get; private set; }  // DiscForItems
    public Guid MaterialConditionId { get; private set; }  // MatCondGUID
    public Guid RoundDiscountType { get; private set; }  // RoundDiscType
    public int AroundType { get; private set; }

    private DistributionDiscount() { }

    public DistributionDiscount(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        int? givingType = null, int? calculationType = null, decimal? percent = null, decimal? value = null,
        decimal? conditionValue = null, Guid? accountId = null, DateTime? startDate = null, DateTime? endDate = null,
        Guid? materialId = null, int? oneTime = null, int? changeValue = null, decimal? conditionValueTo = null,
        Guid? groupId = null, Guid? materialTemplateId = null, Guid? customerConditionId = null,
        long? branchMask = null, bool? discountForItems = null, Guid? materialConditionId = null,
        Guid? roundDiscountType = null, int? aroundType = null)
    {
        SetCard(code, name, latinName, number, security);
        GivingType = givingType ?? GivingType;
        CalculationType = calculationType ?? CalculationType;
        Percent = percent ?? Percent;
        Value = value ?? Value;
        ConditionValue = conditionValue ?? ConditionValue;
        AccountId = accountId ?? AccountId;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        MaterialId = materialId ?? MaterialId;
        OneTime = oneTime ?? OneTime;
        ChangeValue = changeValue ?? ChangeValue;
        ConditionValueTo = conditionValueTo ?? ConditionValueTo;
        GroupId = groupId ?? GroupId;
        MaterialTemplateId = materialTemplateId ?? MaterialTemplateId;
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
        BranchMask = branchMask ?? BranchMask;
        DiscountForItems = discountForItems ?? DiscountForItems;
        MaterialConditionId = materialConditionId ?? MaterialConditionId;
        RoundDiscountType = roundDiscountType ?? RoundDiscountType;
        AroundType = aroundType ?? AroundType;
    }
}
