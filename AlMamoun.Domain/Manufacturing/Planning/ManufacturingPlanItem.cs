namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>نموذج مجدول في خطة التصنيع. الجدول: PSI000</summary>
public class ManufacturingPlanItem : Entity
{
    public string Code { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public decimal Quantity { get; private set; }  // Qty
    public Guid FormId { get; private set; }  // FormGuid
    public int Priority { get; private set; }  // priority
    public Guid StoreId { get; private set; }  // StoreGuid
    public string Notes { get; private set; } = string.Empty;
    public int State { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid OperationId { get; private set; }  // operationGuid
    public decimal Deviation { get; private set; }  // deviation
    public decimal Done { get; private set; }
    public string OrderNo { get; private set; } = string.Empty;  // orderNo
    public Guid OrderId { get; private set; }  // orderNumGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, DateTime? startDate = null, DateTime? endDate = null, decimal? quantity = null,
        Guid? formId = null, int? priority = null, Guid? storeId = null, string? notes = null, int? state = null,
        Guid? operationId = null, decimal? deviation = null, decimal? done = null, string? orderNo = null,
        Guid? orderId = null)
    {
        Code = Limit(code, Code, 100);
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Quantity = quantity ?? Quantity;
        FormId = formId ?? FormId;
        Priority = priority ?? Priority;
        StoreId = storeId ?? StoreId;
        Notes = Limit(notes, Notes, 250);
        State = state ?? State;
        OperationId = operationId ?? OperationId;
        Deviation = deviation ?? Deviation;
        Done = done ?? Done;
        OrderNo = Limit(orderNo, OrderNo, 250);
        OrderId = orderId ?? OrderId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
