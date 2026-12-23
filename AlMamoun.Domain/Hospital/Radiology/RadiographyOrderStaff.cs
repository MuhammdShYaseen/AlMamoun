namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>عامل في طلب الأشعة. الجدول: HosRadioOrderWorker000</summary>
public class RadiographyOrderStaff : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid WorkerId { get; private set; }  // WorkerGUID
    public decimal Wages { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? workerId = null, decimal? wages = null, string? notes = null)
    {
        WorkerId = workerId ?? WorkerId;
        Wages = wages ?? Wages;
        Notes = Limit(notes, Notes, 250);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
