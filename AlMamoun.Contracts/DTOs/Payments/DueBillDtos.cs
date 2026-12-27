namespace AlMamoun.Contracts.DTOs.Payments;

/// <summary>الفواتير الآجلة واستحقاقاتها. الحقل الذي لا يُرسل لا يقيّد النتيجة.</summary>
public sealed record DueBillFilter
{
    /// <summary>أول يوم وآخر يوم، ضمن المدة: تاريخ الاستحقاق، أو تاريخ الفاتورة مع ByBillDate.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public bool ByBillDate { get; init; }
    public Guid? CustomerId { get; init; }
    /// <summary>حساب الفاتورة وما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>شرط زبائن محفوظ.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>شرط فواتير محفوظ. معه لا تظهر الاستحقاقات الافتتاحية.</summary>
    public Guid? BillConditionId { get; init; }
    /// <summary>مركز كلفة الفاتورة وما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    /// <summary>true للمستحق لنا، و false للمستحق علينا.</summary>
    public bool? IsReceivable { get; init; }
    /// <summary>إذا لم تُرسل فما لم يُسدَّد كله: Open وPartial.</summary>
    public IReadOnlyList<SettlementState>? States { get; init; }
    /// <summary>الفواتير الآجلة التي ليس لها شرط دفع أيضاً، واستحقاقها يوم تاريخها.</summary>
    public bool WithoutTerms { get; init; }
    /// <summary>عملة المبالغ في النتيجة. إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
}

/// <param name="IsOpening">استحقاق افتتاحي من سنة سابقة: Id قيده، و Date تاريخ فاتورته الأصلية.</param>
/// <param name="DaysLeft">الأيام الباقية حتى الاستحقاق، وسالب إذا تأخر.</param>
/// <param name="Amount">ما على الفاتورة بعد دفعتها الأولى.</param>
public sealed record DueBillRow(
    Guid Id, bool IsOpening, int Number, DateTime Date, Guid BillTypeId, string BillTypeName, Guid CustomerId, string CustomerName, Guid AccountId,
    DateTime DueDate, int DaysLeft, bool IsReceivable, decimal Amount, decimal Settled, SettlementState State, Guid CostCenterId, Guid BranchId,
    long VendorNumber, long SalesmanNumber, string Notes)
{
    public decimal Remaining => Amount - Settled;
}

/// <summary>المبالغ موجبة للمستحق لنا، وسالبة للمستحق علينا.</summary>
/// <param name="Key">معرّف الزبون أو المركز، أو التاريخ، أو رقم المندوب أو البائع.</param>
public sealed record DueBillGroup(string Key, string Name, int Count, decimal Amount, decimal Settled)
{
    public decimal Remaining => Amount - Settled;
}

/// <summary>تنبيه الاستحقاق لنمط فواتير.</summary>
/// <param name="Days">كم يوماً قبل الاستحقاق يبدأ التنبيه.</param>
public sealed record DueAlertResponse(Guid BillTypeId, string BillTypeName, bool IsEnabled, int Days);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DueAlertRequest
{
    public bool? IsEnabled { get; init; }
    public int? Days { get; init; }
}

/// <summary>استحقاق افتتاحي: باقي فاتورة من سنة سابقة، يُسجّل بقيد مرحّل.</summary>
public sealed record OpeningDueRequest
{
    /// <summary>حساب الزبون أو المورد.</summary>
    public required Guid AccountId { get; init; }
    public required Guid ContraAccountId { get; init; }
    /// <summary>true للمستحق لنا، و false للمستحق علينا.</summary>
    public bool IsReceivable { get; init; } = true;
    /// <summary>بعملة CurrencyId.</summary>
    public required decimal Value { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    /// <summary>تاريخ القيد.</summary>
    public required DateTime Date { get; init; }
    public required DateTime DueDate { get; init; }
    /// <summary>تاريخ الفاتورة الأصلية.</summary>
    public DateTime? OriginDate { get; init; }
    /// <summary>نمط الفاتورة الأصلية. إذا لم يُرسل فنمط أول المدة.</summary>
    public Guid? BillTypeId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public string? Notes { get; init; }
}
