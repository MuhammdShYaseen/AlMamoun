namespace AlMamoun.Domain.Settings.Customization;

/// <summary>مصدر حركات لبند في تقرير تحليلي. الجدول: es000</summary>
public class AnalyticalReportItemSource : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid SourceId { get; private set; }  // SrcGUID

    private AnalyticalReportItemSource() { }

    internal AnalyticalReportItemSource(Guid parentId, Guid sourceId)
    {
        ParentId = parentId;
        SourceId = NotEmpty(sourceId);
    }
}
