namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف موزع. الجدول: DistDistributorTarget000</summary>
public class DistributorTarget : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGUID
    public Guid DistributorId { get; private set; }  // DistGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal TargetQuantity { get; private set; }  // TargetQty
    public decimal TargetValue { get; private set; }  // TargetVal
    public decimal GeneralTargetValue { get; private set; }  // GeneralTargetVal
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurGuid
    public decimal CurrencyRate { get; private set; }  // CurVal
    public int Number { get; private set; }  // Number (float)
    public Guid BranchId { get; private set; }  // BranchGUID
    public int PriceType { get; private set; }

    private DistributorTarget() { }

    public DistributorTarget(Guid periodId, Guid distributorId)
    {
        PeriodId = NotEmpty(periodId);
        DistributorId = NotEmpty(distributorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialId = null, decimal? targetQuantity = null, decimal? targetValue = null,
        decimal? generalTargetValue = null, string? notes = null, int? security = null, Guid? currencyId = null,
        decimal? currencyRate = null, int? number = null, Guid? branchId = null, int? priceType = null)
    {
        MaterialId = materialId ?? MaterialId;
        TargetQuantity = targetQuantity ?? TargetQuantity;
        TargetValue = targetValue ?? TargetValue;
        GeneralTargetValue = generalTargetValue ?? GeneralTargetValue;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Number = number ?? Number;
        BranchId = branchId ?? BranchId;
        PriceType = priceType ?? PriceType;
    }
}
