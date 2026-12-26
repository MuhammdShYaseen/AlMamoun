namespace AlMamoun.Domain.Settings.Customization;

/// <summary>ترتيب نمط فاتورة بين الأنماط في تقرير. الجدول: BillNumberOrder000. المصدر: GetBillindexOrder.</summary>
/// <remarks>لا يوجد عمود معرّف للسطر في هذا الجدول: عمود GUID فيه هو معرّف نمط الفاتورة، و Id غير مخزّن.</remarks>
public class BillTypeReportOrder : AggregateRoot
{
    public Guid BillTypeId { get; private set; }  // GUID
    public int Position { get; private set; }  // orderindex

    /// <summary>مجموعة الأنماط التي يرتبها التقرير معاً.</summary>
    public string Category { get; private set; } = string.Empty;  // BillType

    public string ReportName { get; private set; } = string.Empty;

    private BillTypeReportOrder() { }

    public BillTypeReportOrder(Guid billTypeId, string reportName, string category, int position)
    {
        BillTypeId = NotEmpty(billTypeId);
        ReportName = NotBlank(reportName, ReportName, 250);
        Category = Limit(category, Category, 250);
        MoveTo(position);
    }

    public void MoveTo(int position) => Position = position;
}
