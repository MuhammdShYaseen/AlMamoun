namespace AlMamoun.Domain.Hospital.Surgery;

/// <summary>عضو في فريق الجراحة. الجدول: HosSurgeryWorker000</summary>
public class SurgeryStaff : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid WorkerId { get; private set; }  // WorkerGUID
    public string WorkNature { get; private set; } = string.Empty;
    public decimal Ratio { get; private set; }
    public decimal Income { get; private set; }
    public string Description { get; private set; } = string.Empty;  // Desc

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? workerId = null, string? workNature = null, decimal? ratio = null, decimal? income = null,
        string? description = null)
    {
        WorkerId = workerId ?? WorkerId;
        WorkNature = Limit(workNature, WorkNature, 250);
        Ratio = ratio ?? Ratio;
        Income = income ?? Income;
        Description = Limit(description, Description, 250);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
