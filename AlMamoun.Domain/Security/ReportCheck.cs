namespace AlMamoun.Domain.Security;

/// <summary>مطابقة سطر في تقرير. الجدول: rch000</summary>
public class ReportCheck : AggregateRoot
{
    public Guid ObjectId { get; private set; }  // ObjGUID
    public Guid UserId { get; private set; }  // UserGUID
    public DateTime CheckDate { get; private set; } = NoDate;  // Date
    public int Type { get; private set; }  // Type (float)

    private ReportCheck() { }

    public ReportCheck(Guid objectId, Guid userId)
    {
        ObjectId = NotEmpty(objectId);
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(DateTime? checkDate = null, int? type = null)
    {
        CheckDate = checkDate ?? CheckDate;
        Type = type ?? Type;
    }
}
