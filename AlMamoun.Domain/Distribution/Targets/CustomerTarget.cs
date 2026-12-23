namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف زبون. الجدول: DistCustTarget000</summary>
public class CustomerTarget : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGUID
    public Guid CustomerId { get; private set; }  // CustGUID
    public decimal CustomerCalculatedTarget { get; private set; }  // CustCalcedTarget
    public decimal CustomerTargetValue { get; private set; }  // CustTarget
    public decimal TotalCustomerCalculatedTarget { get; private set; }  // TotalCustCalcedTarget
    public decimal TotalCustomerTarget { get; private set; }  // TotalCustTarget
    public string Unit { get; private set; } = string.Empty;  // Unity
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid DistributorId { get; private set; }  // DistGUID
    public Guid CurrencyId { get; private set; }  // CurGuid
    public decimal CurrencyRate { get; private set; }  // CurVal
    public Guid BranchId { get; private set; }  // BranchGUID
    public int PriceType { get; private set; }
    public decimal CustomerDistributorRatio { get; private set; }  // CustDistRatio

    private CustomerTarget() { }

    public CustomerTarget(Guid periodId, Guid customerId)
    {
        PeriodId = NotEmpty(periodId);
        CustomerId = NotEmpty(customerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? customerCalculatedTarget = null, decimal? customerTargetValue = null,
        decimal? totalCustomerCalculatedTarget = null, decimal? totalCustomerTarget = null, string? unit = null,
        string? notes = null, int? security = null, Guid? distributorId = null, Guid? currencyId = null,
        decimal? currencyRate = null, Guid? branchId = null, int? priceType = null,
        decimal? customerDistributorRatio = null)
    {
        CustomerCalculatedTarget = customerCalculatedTarget ?? CustomerCalculatedTarget;
        CustomerTargetValue = customerTargetValue ?? CustomerTargetValue;
        TotalCustomerCalculatedTarget = totalCustomerCalculatedTarget ?? TotalCustomerCalculatedTarget;
        TotalCustomerTarget = totalCustomerTarget ?? TotalCustomerTarget;
        Unit = Limit(unit, Unit, 100);
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        DistributorId = distributorId ?? DistributorId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        BranchId = branchId ?? BranchId;
        PriceType = priceType ?? PriceType;
        CustomerDistributorRatio = customerDistributorRatio ?? CustomerDistributorRatio;
    }
}
