namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>اختيار أسطر القيود في تقارير الحسابات. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public record EntryReportFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>أول تاريخ ترحيل. القيد غير المرحّل لا يتأثر بتاريخ الترحيل.</summary>
    public DateTime? PostedFrom { get; init; }
    public DateTime? PostedTo { get; init; }
    public EntryPosting Posting { get; init; }
    /// <summary>عملة التقرير. إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>يشمل ما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق المالية. القيود اليدوية نمطها 00000000-0000-0000-0000-000000000000.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>كامل فئة السطر.</summary>
    public string? Class { get; init; }
    /// <summary>جزء من بيان السطر أو القيد.</summary>
    public string? NotesContain { get; init; }
    /// <summary>لا يرد في بيان السطر ولا في بيان القيد.</summary>
    public string? NotesExclude { get; init; }
    /// <summary>يشمل ما تحته.</summary>
    public Guid? ContraAccountId { get; init; }
    /// <summary>شرط سندات محفوظ. يقيّد قيود السندات وحدها.</summary>
    public Guid? VoucherConditionId { get; init; }
    /// <summary>شرط فواتير محفوظ. يقيّد قيود الفواتير وحدها.</summary>
    public Guid? BillConditionId { get; init; }
    /// <summary>أسطر أقلام هذه المادة في قيود الفواتير المفصّلة.</summary>
    public Guid? MaterialId { get; init; }
    /// <summary>أسطر أقلام مواد هذه المجموعة وما تحتها.</summary>
    public Guid? MaterialGroupId { get; init; }
    /// <summary>مستندات أضافها هذا المستخدم أو عدّلها، حسب سجل العمليات، ومعها الفواتير المسجّلة باسمه. المصدر: repJournal و RepCostGL.</summary>
    public Guid? RecordedById { get; init; }
}
