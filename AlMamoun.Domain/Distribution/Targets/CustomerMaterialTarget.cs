namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف مادة لزبون. الجدول: DistCustMatTarget000</summary>
public class CustomerMaterialTarget : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGUID
    public Guid CustomerId { get; private set; }  // CustGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal CustomerRatio { get; private set; }  // CustRatio
    public decimal CustomerTarget { get; private set; }  // CustTarget
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public decimal ExpectedCustomerTarget { get; private set; }  // ExpectedCustTarget
    public int Unit { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID

    private CustomerMaterialTarget() { }

    public CustomerMaterialTarget(Guid periodId, Guid customerId, Guid materialId)
    {
        PeriodId = NotEmpty(periodId);
        CustomerId = NotEmpty(customerId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? customerRatio = null, decimal? customerTarget = null, string? notes = null, int? security = null,
        decimal? expectedCustomerTarget = null, int? unit = null, Guid? branchId = null)
    {
        CustomerRatio = customerRatio ?? CustomerRatio;
        CustomerTarget = customerTarget ?? CustomerTarget;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        ExpectedCustomerTarget = expectedCustomerTarget ?? ExpectedCustomerTarget;
        Unit = unit ?? Unit;
        BranchId = branchId ?? BranchId;
    }
}
