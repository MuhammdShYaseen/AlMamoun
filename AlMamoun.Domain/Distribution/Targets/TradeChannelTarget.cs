namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف قناة تجارية. الجدول: DisTChTarget000</summary>
public class TradeChannelTarget : AggregateRoot
{
    public int Number { get; private set; }
    public Guid TradeChannelId { get; private set; }  // TCHGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public int Unit { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public Guid PeriodId { get; private set; }  // PeriodGUID

    private TradeChannelTarget() { }

    public TradeChannelTarget(Guid periodId, Guid tradeChannelId, Guid materialId)
    {
        PeriodId = NotEmpty(periodId);
        TradeChannelId = NotEmpty(tradeChannelId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? quantity = null, string? notes = null, int? security = null, int? unit = null,
        Guid? branchId = null)
    {
        Number = number ?? Number;
        Quantity = quantity ?? Quantity;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        Unit = unit ?? Unit;
        BranchId = branchId ?? BranchId;
    }
}
