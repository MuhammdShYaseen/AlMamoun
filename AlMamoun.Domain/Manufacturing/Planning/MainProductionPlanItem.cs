namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>مادة في الخطة الرئيسية. الجدول: MainProductionPlanItem000</summary>
public class MainProductionPlanItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid ProductionLineId { get; private set; }  // ProductionLineGuid
    public Guid MaterialId { get; private set; }  // MaterialGuid
    public decimal PlannedQuantity { get; private set; }  // PlanedQty
    public decimal JobOrderQuantity { get; private set; }  // JobOrderQty
    public decimal JobOrderAverage { get; private set; }  // JobOrderAvarage
    public decimal MinLimit { get; private set; }
    public decimal SafeStock { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? productionLineId = null, Guid? materialId = null, decimal? plannedQuantity = null,
        decimal? jobOrderQuantity = null, decimal? jobOrderAverage = null, decimal? minLimit = null,
        decimal? safeStock = null)
    {
        ProductionLineId = productionLineId ?? ProductionLineId;
        MaterialId = materialId ?? MaterialId;
        PlannedQuantity = plannedQuantity ?? PlannedQuantity;
        JobOrderQuantity = jobOrderQuantity ?? JobOrderQuantity;
        JobOrderAverage = jobOrderAverage ?? JobOrderAverage;
        MinLimit = minLimit ?? MinLimit;
        SafeStock = safeStock ?? SafeStock;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
