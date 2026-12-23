namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف عام لمادة. الجدول: DisGeneralTarget000</summary>
public class MaterialGeneralTarget : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGUID
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public decimal SalesQuantity { get; private set; }  // SalesQty
    public int Unit { get; private set; }
    public int SalesUnit { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public long PeriodsMask { get; private set; }

    private MaterialGeneralTarget() { }

    public MaterialGeneralTarget(Guid periodId, Guid materialId)
    {
        PeriodId = NotEmpty(periodId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        DateTime? startDate = null, DateTime? endDate = null, decimal? quantity = null, string? notes = null,
        int? security = null, decimal? salesQuantity = null, int? unit = null, int? salesUnit = null,
        Guid? branchId = null, long? periodsMask = null)
    {
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Quantity = quantity ?? Quantity;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        SalesQuantity = salesQuantity ?? SalesQuantity;
        Unit = unit ?? Unit;
        SalesUnit = salesUnit ?? SalesUnit;
        BranchId = branchId ?? BranchId;
        PeriodsMask = periodsMask ?? PeriodsMask;
    }
}
