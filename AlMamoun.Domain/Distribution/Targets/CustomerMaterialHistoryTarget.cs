namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف مبني على مبيعات سابقة. الجدول: DistMatCustTarget000</summary>
public class CustomerMaterialHistoryTarget : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public Guid CustomerId { get; private set; }  // CustGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public Guid GroupId { get; private set; }  // GroupGuid
    public int Unit { get; private set; }
    public decimal SalesQuantity { get; private set; }  // SalesQty
    public decimal SalesValue { get; private set; }  // SalesVal
    public decimal AverageQuantity { get; private set; }  // AvgQty
    public decimal AverageValue { get; private set; }  // AvgVal
    public decimal TargetQuantity { get; private set; }  // TargetQty
    public decimal TargetValue { get; private set; }  // TargetVal
    public int Security { get; private set; }

    private CustomerMaterialHistoryTarget() { }

    public CustomerMaterialHistoryTarget(Guid periodId, Guid customerId, Guid materialId)
    {
        PeriodId = NotEmpty(periodId);
        CustomerId = NotEmpty(customerId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? groupId = null, int? unit = null, decimal? salesQuantity = null, decimal? salesValue = null,
        decimal? averageQuantity = null, decimal? averageValue = null, decimal? targetQuantity = null,
        decimal? targetValue = null, int? security = null)
    {
        GroupId = groupId ?? GroupId;
        Unit = unit ?? Unit;
        SalesQuantity = salesQuantity ?? SalesQuantity;
        SalesValue = salesValue ?? SalesValue;
        AverageQuantity = averageQuantity ?? AverageQuantity;
        AverageValue = averageValue ?? AverageValue;
        TargetQuantity = targetQuantity ?? TargetQuantity;
        TargetValue = targetValue ?? TargetValue;
        Security = security ?? Security;
    }
}
