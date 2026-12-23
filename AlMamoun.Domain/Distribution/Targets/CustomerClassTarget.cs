namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف تصنيف زبائن. الجدول: DistCustClassesTarget000</summary>
public class CustomerClassTarget : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public Guid CustomerClassId { get; private set; }  // CustClassGuid
    public Guid MaterialTemplateId { get; private set; }  // MatTemplateGuid
    public Guid CurrencyId { get; private set; }  // CurGuid
    public decimal CurrencyRate { get; private set; }  // CurVal
    public decimal TargetValue { get; private set; }  // TargetVal
    public Guid BranchId { get; private set; }  // BranchGUID

    private CustomerClassTarget() { }

    public CustomerClassTarget(Guid periodId, Guid customerClassId)
    {
        PeriodId = NotEmpty(periodId);
        CustomerClassId = NotEmpty(customerClassId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialTemplateId = null, Guid? currencyId = null, decimal? currencyRate = null,
        decimal? targetValue = null, Guid? branchId = null)
    {
        MaterialTemplateId = materialTemplateId ?? MaterialTemplateId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        TargetValue = targetValue ?? TargetValue;
        BranchId = branchId ?? BranchId;
    }
}
