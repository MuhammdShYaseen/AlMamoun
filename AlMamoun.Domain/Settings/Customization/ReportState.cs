namespace AlMamoun.Domain.Settings.Customization;

/// <summary>آخر حالة تركها المستخدم في شاشة تقرير. الجدول: rvState000. المصدر: prcSaveReportState.</summary>
public class ReportState : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGuid

    // الاسم لا يحوي كلمة Type عمداً: حفظ الحالة لا يعدّه IUsageChecker استعمالاً يمنع حذف النمط
    public Guid SourceId { get; private set; }  // TypeGuid

    public int ReportId { get; private set; }
    public string State { get; private set; } = string.Empty;

    private ReportState() { }

    public ReportState(Guid userId, int reportId, Guid sourceId)
    {
        Ensure(reportId != 0, "Required", Messages.ValueRequired, nameof(reportId));
        UserId = userId;
        ReportId = reportId;
        SourceId = sourceId;
    }

    public void Update(string state) => State = Limit(state, State, 1000);
}
