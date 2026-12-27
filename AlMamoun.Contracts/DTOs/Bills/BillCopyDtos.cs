namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>
/// اختيار فواتير نمط واحد. الحقل الذي لا يُرسل لا يقيّد الاختيار. شروط المواد والأقلام تختار الفاتورة إذا طابقها قلم واحد،
/// ولا يُؤخذ منها إلا الأقلام المطابقة.
/// </summary>
public sealed record BillSelection
{
    public required Guid BillTypeId { get; init; }
    /// <summary>فواتير بعينها من بين المطابقة، كالتي أشّر عليها المستخدم في القائمة.</summary>
    public IReadOnlyList<Guid>? BillIds { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public int? NumberFrom { get; init; }
    public int? NumberTo { get; init; }
    public Guid? CustomerId { get; init; }
    /// <summary>حساب الفاتورة. يشمل ما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>شرط زبائن محفوظ.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>يستثني الفواتير التي بلا زبون.</summary>
    public bool WithCustomerOnly { get; init; }
    /// <summary>الفواتير التي بلا زبون وحدها، كفواتير النقد اليومية.</summary>
    public bool WithoutCustomerOnly { get; init; }
    /// <summary>مستودع الفاتورة. يشمل ما تحته.</summary>
    public Guid? StoreId { get; init; }
    public Guid? BranchId { get; init; }
    public PaymentMethod? PaymentMethod { get; init; }
    public bool? IsPosted { get; init; }
    public string? NotesContain { get; init; }
    public string? NotesNotContain { get; init; }
    /// <summary>يشمل ما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>مركز الكلفة يُطابق الأقلام واحداً واحداً، وإلا فيُطابق رأس الفاتورة.</summary>
    public bool CostCenterOfItems { get; init; }

    // ── شروط على الأقلام ──────────────────────────────────────────────────
    /// <summary>المجموعة وما تحتها، أو مواد المجموعة التجميعية.</summary>
    public Guid? MaterialGroupId { get; init; }
    /// <summary>شرط مواد محفوظ.</summary>
    public Guid? MaterialConditionId { get; init; }
    /// <summary>شرط فواتير محفوظ.</summary>
    public Guid? BillConditionId { get; init; }
}

/// <summary>فاتورة أُخذت منها فاتورة أخرى من قبل.</summary>
public sealed record BillReference(Guid Id, int Number, DateTime Date, string TypeName);

/// <param name="Copies">نسخها الموجودة.</param>
/// <param name="CollectedIn">الفواتير المجمّعة التي دخلت فيها.</param>
/// <param name="IsPartial">بعض أقلامها فقط يطابق الاختيار.</param>
public sealed record SelectedBill(BillSummary Bill, IReadOnlyList<BillReference> Copies, IReadOnlyList<BillReference> CollectedIn, bool IsPartial);

public record BillCopyRequest
{
    public required BillSelection Selection { get; init; }
    /// <summary>نمط الفواتير الجديدة.</summary>
    public required Guid ToTypeId { get; init; }
    /// <summary>ترحيل الفواتير الجديدة إذا كان نمطها يرحّل آلياً. و false يتركها دون ترحيل.</summary>
    public bool Post { get; init; } = true;
    /// <summary>حذف ما أُخذ من الفواتير الأصلية: الفاتورة كلها، أو الأقلام المطابقة وحدها إذا بقي غيرها.</summary>
    public bool DeleteSource { get; init; }
    /// <summary>يشمل ما نُسخ أو جُمع من قبل. دونه يُتجاوز.</summary>
    public bool Again { get; init; }
}

public sealed record BillCollectRequest : BillCopyRequest
{
    /// <summary>فاتورة لكل يوم بتاريخه، وإلا ففاتورة واحدة بالتاريخ Date.</summary>
    public bool Daily { get; init; }
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    /// <summary>زبون الفواتير المجمّعة بدل زبائن الأصل. وما اختلف فيه وحده لا يمنع التجميع، ومثله الحقول الثلاثة التالية.</summary>
    public Guid? ToCustomerId { get; init; }
    /// <summary>الحساب الذي تُسجّل عليه.</summary>
    public Guid? ToAccountId { get; init; }
    /// <summary>مستودع الفواتير المجمّعة وكل أقلامها.</summary>
    public Guid? ToStoreId { get; init; }
    /// <summary>مركز كلفة الفواتير المجمّعة وكل أقلامها.</summary>
    public Guid? ToCostCenterId { get; init; }
}

public sealed record BillCopyResult(IReadOnlyList<NewBill> Bills, IReadOnlyList<DomainWarning> Warnings);

/// <param name="SourceNumbers">أرقام الفواتير التي أُخذت منها.</param>
public sealed record NewBill(Guid Id, int Number, DateTime Date, decimal NetTotal, IReadOnlyList<int> SourceNumbers);

/// <summary>توليد فاتورة من فاتورة واحدة، كالمرتجع من المبيع.</summary>
public sealed record GenerateBillRequest
{
    /// <summary>إذا لم يُرسل فهو نمط المرتجع المرتبط بنمط الفاتورة.</summary>
    public Guid? ToTypeId { get; init; }
    /// <summary>إذا لم يُرسل فهو تاريخ الفاتورة الأصل.</summary>
    public DateTime? Date { get; init; }
    public string? Notes { get; init; }
    /// <summary>الأقلام المطلوبة. إذا لم تُرسل فكل الأقلام، ومعها حسميات الفاتورة وإضافاتها.</summary>
    public IReadOnlyList<GenerateBillItem>? Items { get; init; }
    /// <summary>ربط الفاتورتين، فتظهر كل منهما في الفواتير المرتبطة بالأخرى.</summary>
    public bool Relate { get; init; } = true;
}

public sealed record GenerateBillItem
{
    /// <summary>رقم القلم في الفاتورة الأصل.</summary>
    public required int Number { get; init; }
    /// <summary>بوحدة القلم، ولا تزيد على كميته.</summary>
    public required decimal Quantity { get; init; }
    public decimal BonusQuantity { get; init; }
    /// <summary>من أرقام القلم نفسه. إذا لم تُرسل فكل أرقامه.</summary>
    public IReadOnlyList<string>? SerialNumbers { get; init; }
}
