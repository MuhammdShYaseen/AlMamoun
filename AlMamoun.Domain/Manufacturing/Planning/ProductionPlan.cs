namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>خطة إنتاج. الجدول: ProductionPlan000</summary>
public class ProductionPlan : AggregateRoot
{
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public decimal PlannedQuantityTolerance { get; private set; }  // PlanedQtyTolerance
    public decimal TargetQuantityTolerance { get; private set; }  // TargetQtyTolerance
    public decimal JobOrdersQuantity { get; private set; }  // JobOrdersQty
    public Guid FromPeriod { get; private set; }
    public Guid ToPeriod { get; private set; }
    public Guid ProductionLineId { get; private set; }  // ProductionLineGuid
    public Guid GroupId { get; private set; }  // GroupGuid
    public int Unit { get; private set; }
    public int QuantityAvailabilityOption { get; private set; }
    public bool ShowJobOrderAverage { get; private set; }  // ShowJobOrderAvarage
    public bool ShowSafeStock { get; private set; }
    public bool ShowMaterialLimit { get; private set; }
    public bool ShowJobOrderAverageQuantity { get; private set; }  // ShowJobOrderAvarageQty

    private ProductionPlan() { }

    public ProductionPlan(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, int? security = null, DateTime? date = null,
        decimal? plannedQuantityTolerance = null, decimal? targetQuantityTolerance = null,
        decimal? jobOrdersQuantity = null, Guid? fromPeriod = null, Guid? toPeriod = null,
        Guid? productionLineId = null, Guid? groupId = null, int? unit = null, int? quantityAvailabilityOption = null,
        bool? showJobOrderAverage = null, bool? showSafeStock = null, bool? showMaterialLimit = null,
        bool? showJobOrderAverageQuantity = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        Security = security ?? Security;
        Date = date ?? Date;
        PlannedQuantityTolerance = plannedQuantityTolerance ?? PlannedQuantityTolerance;
        TargetQuantityTolerance = targetQuantityTolerance ?? TargetQuantityTolerance;
        JobOrdersQuantity = jobOrdersQuantity ?? JobOrdersQuantity;
        FromPeriod = fromPeriod ?? FromPeriod;
        ToPeriod = toPeriod ?? ToPeriod;
        ProductionLineId = productionLineId ?? ProductionLineId;
        GroupId = groupId ?? GroupId;
        Unit = unit ?? Unit;
        QuantityAvailabilityOption = quantityAvailabilityOption ?? QuantityAvailabilityOption;
        ShowJobOrderAverage = showJobOrderAverage ?? ShowJobOrderAverage;
        ShowSafeStock = showSafeStock ?? ShowSafeStock;
        ShowMaterialLimit = showMaterialLimit ?? ShowMaterialLimit;
        ShowJobOrderAverageQuantity = showJobOrderAverageQuantity ?? ShowJobOrderAverageQuantity;
    }
}
