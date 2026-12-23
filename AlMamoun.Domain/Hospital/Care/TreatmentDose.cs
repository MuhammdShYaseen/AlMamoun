namespace AlMamoun.Domain.Hospital.Care;

/// <summary>جرعة في خطة العلاج. الجدول: HosTreatmentPlanDetails000</summary>
public class TreatmentDose : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public decimal Quantity { get; private set; }  // Qty
    public Guid WorkerId { get; private set; }  // WorkerGuid
    public DateTime DoseTime { get; private set; } = NoDate;
    public DateTime ActualDoseTime { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public int Status { get; private set; }
    public decimal Dose { get; private set; }
    public int Unit { get; private set; }  // unity

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? storeId = null, Guid? materialId = null, decimal? quantity = null, Guid? workerId = null,
        DateTime? doseTime = null, DateTime? actualDoseTime = null, string? notes = null, int? status = null,
        decimal? dose = null, int? unit = null)
    {
        StoreId = storeId ?? StoreId;
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
        WorkerId = workerId ?? WorkerId;
        DoseTime = doseTime ?? DoseTime;
        ActualDoseTime = actualDoseTime ?? ActualDoseTime;
        Notes = Limit(notes, Notes, 250);
        Status = status ?? Status;
        Dose = dose ?? Dose;
        Unit = unit ?? Unit;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
