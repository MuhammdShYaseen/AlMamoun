namespace AlMamoun.Domain.Settings;

/// <summary>بند في سجل الصيانة. الجدول: MaintenanceLogItem000</summary>
public class MaintenanceLogItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public byte Severity { get; private set; }
    public DateTime LogTime { get; private set; } = NoDate;
    public Guid ErrorSourceId1 { get; private set; }  // ErrorSourceGUID1
    public int ErrorSourceType1 { get; private set; }
    public Guid ErrorSourceId2 { get; private set; }  // ErrorSourceGUID2
    public int ErrorSourceType2 { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        byte? severity = null, DateTime? logTime = null, Guid? errorSourceId1 = null, int? errorSourceType1 = null,
        Guid? errorSourceId2 = null, int? errorSourceType2 = null, string? notes = null)
    {
        Severity = severity ?? Severity;
        LogTime = logTime ?? LogTime;
        ErrorSourceId1 = errorSourceId1 ?? ErrorSourceId1;
        ErrorSourceType1 = errorSourceType1 ?? ErrorSourceType1;
        ErrorSourceId2 = errorSourceId2 ?? ErrorSourceId2;
        ErrorSourceType2 = errorSourceType2 ?? ErrorSourceType2;
        Notes = Limit(notes, Notes);
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
