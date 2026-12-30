namespace AlMamoun.Domain.Security;

/// <summary>علامة مراجعة على سطر في تقرير. الجدول: rch000</summary>
public class ReportCheck : AggregateRoot
{
    /// <summary>سطر القيد أو القيد أو القلم أو الفاتورة، حسب التقرير.</summary>
    public Guid ObjectId { get; private set; }  // ObjGUID
    /// <summary>من راجعه. فارغ لما وُضع دون تسجيل دخول.</summary>
    public Guid UserId { get; private set; }  // UserGUID
    public DateTime CheckDate { get; private set; } = NoDate;  // Date
    public CheckedReport Report { get; private set; }  // Type (float)

    private ReportCheck() { }

    public ReportCheck(CheckedReport report, Guid objectId, Guid userId, DateTime date)
    {
        Report = report;
        ObjectId = NotEmpty(objectId);
        UserId = userId;
        CheckDate = date;
    }

    /// <summary>لا يزيل المستخدم علامة غيره، إلا التي بلا صاحب. المصدر: repSaveRepCheck.</summary>
    public bool CanBeRemovedBy(Guid userId) => UserId == userId || UserId == Guid.Empty;
}
