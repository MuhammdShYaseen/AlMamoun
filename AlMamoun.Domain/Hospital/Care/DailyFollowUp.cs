namespace AlMamoun.Domain.Hospital.Care;

/// <summary>متابعة يومية. الجدول: hosFDailyFollowing000</summary>
public class DailyFollowUp : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public DateTime Date { get; private set; } = NoDate;
    public Guid WorkerId { get; private set; }  // WorkerGUID
    public string Therapy { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public int Type { get; private set; }

    private DailyFollowUp() { }

    public DailyFollowUp(Guid fileId)
    {
        FileId = NotEmpty(fileId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, Guid? workerId = null, string? therapy = null,
        int? security = null, int? type = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        WorkerId = workerId ?? WorkerId;
        Therapy = Limit(therapy, Therapy, 250);
        Security = security ?? Security;
        Type = type ?? Type;
    }
}
