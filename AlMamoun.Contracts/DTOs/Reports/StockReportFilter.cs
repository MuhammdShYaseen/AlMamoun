namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>اختيار أقلام الفواتير في تقارير المواد. الحقل الذي لا يُرسل لا يقيّد الاختيار. الطلبيات لا تدخل.</summary>
public record StockReportFilter
{
    public DateTime? From { get; init; }
    /// <summary>إذا لم يُرسل فاليوم.</summary>
    public DateTime? To { get; init; }
    /// <summary>الكمية والسعر الوسطي لا يتغيران إلا بالترحيل، فالفواتير غير المرحّلة للمراجعة.</summary>
    public EntryPosting Posting { get; init; }
    public ReportUnit Unit { get; init; } = ReportUnit.Default;
    /// <summary>إذا لم تُرسل فالعملة الأساسية. كل قلم يُحوّل بسعر فاتورته أو بسعر يومها.</summary>
    public Guid? CurrencyId { get; init; }

    public Guid? MaterialId { get; init; }
    /// <summary>المجموعة وما تحتها، أو مواد المجموعة التجميعية.</summary>
    public Guid? GroupId { get; init; }
    /// <summary>شرط مواد محفوظ.</summary>
    public Guid? ConditionId { get; init; }
    public MaterialType? MaterialType { get; init; }

    /// <summary>يشمل ما تحته.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>يشمل ما تحته. القلم الذي بلا مركز يأخذ مركز فاتورته.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    /// <summary>الفواتير المسجّلة باسم هذا المستخدم.</summary>
    public Guid? RecordedById { get; init; }
    public Guid? CustomerId { get; init; }
    /// <summary>فواتير زبائن هذا الحساب وما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>شرط زبائن محفوظ.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>شرط فواتير محفوظ.</summary>
    public Guid? BillConditionId { get; init; }
    public PaymentMethod? PaymentMethod { get; init; }
    public long? SalesmanNumber { get; init; }
    public long? VendorNumber { get; init; }
    /// <summary>كامل فئة القلم.</summary>
    public string? Class { get; init; }
    /// <summary>جزء من بيان القلم أو الفاتورة.</summary>
    public string? NotesContain { get; init; }
    /// <summary>لا يرد في بيان القلم ولا في بيان الفاتورة.</summary>
    public string? NotesExclude { get; init; }
}
