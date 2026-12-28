namespace AlMamoun.Contracts.DTOs.Allotments;

/// <summary>بطاقة تخصيص. في التعديل: ما لا يُرسل يبقى كما هو.</summary>
public sealed record AllotmentRequest
{
    public string? Name { get; init; }
    /// <summary>بيان القيود المولّدة، إذا لم يُرسل بيان عند التوليد.</summary>
    public string? Notes { get; init; }
    /// <summary>فرع القيود المولّدة. لا يتغير بعد توليد قيود.</summary>
    public Guid? BranchId { get; init; }
    public int? Security { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<AllocationRequest>? Allocations { get; init; }
}

/// <summary>مبلغ يوزَّع بالتساوي على أشهر.</summary>
public sealed record AllocationRequest
{
    /// <summary>معرّف السطر الموجود ليُعدّل في مكانه. السطر الذي وُلّدت قيوده لا يتغير قبل حذفها.</summary>
    public Guid? Id { get; init; }
    /// <summary>المصروف المدفوع مقدماً. وللإيراد المقبوض مقدماً: حساب الإيراد.</summary>
    public required Guid CreditAccountId { get; init; }
    /// <summary>حساب المصروف. وللإيراد المقبوض مقدماً: حساب الإيراد المؤجل.</summary>
    public required Guid DebitAccountId { get; init; }
    /// <summary>المبلغ كله بالعملة الأساسية.</summary>
    public decimal Total { get; init; }
    /// <summary>أي يوم في الشهر الأول.</summary>
    public required DateTime FromMonth { get; init; }
    /// <summary>أي يوم في الشهر الأخير.</summary>
    public required DateTime ToMonth { get; init; }
}

public sealed record AllotmentSummary(
    Guid Id, int Number, string Name, string Notes, Guid BranchId, decimal Total, DateTime? FromMonth, DateTime? ToMonth, bool IsGenerated);

/// <param name="Recorded">ما سُجّل في قيود الأشهر حتى الآن.</param>
public sealed record AllocationResponse(
    Guid Id, int Number, Guid CreditAccountId, string CreditAccountName, Guid DebitAccountId, string DebitAccountName,
    decimal Total, int MonthsCount, decimal MonthPortion, DateTime FromMonth, DateTime ToMonth, decimal Recorded)
{
    public decimal Remaining => Total - Recorded;
}

/// <param name="Month">أول يوم في الشهر.</param>
/// <param name="Amount">مجموع حصص الشهر. وإذا وُلّد قيده فهو ما سُجّل فيه.</param>
/// <param name="EntryId">null إذا لم يولَّد قيد الشهر.</param>
public sealed record AllotmentMonth(DateTime Month, decimal Amount, Guid? EntryId, int? EntryNumber, DateTime? EntryDate, bool IsPosted);

public sealed record AllotmentDetails(
    Guid Id, int Number, string Name, string Notes, Guid BranchId, int Security,
    IReadOnlyList<AllocationResponse> Allocations, IReadOnlyList<AllotmentMonth> Months);

/// <summary>توليد قيود شهر واحد أو كل أشهر المدة المالية.</summary>
public sealed record AllotmentEntriesRequest
{
    /// <summary>لشهر واحد: تاريخ قيده. وتركه يعني كل الأشهر، وتاريخ كل قيد أول شهره.</summary>
    public DateTime? Date { get; init; }
    /// <summary>عند توليد كل الأشهر: أولها. إذا لم يُرسل فهو بداية المدة المالية في إعدادات الملف.</summary>
    public DateTime? From { get; init; }
    /// <summary>عند توليد كل الأشهر: آخرها. إذا لم يُرسل فهو نهاية المدة المالية.</summary>
    public DateTime? To { get; init; }
    /// <summary>يستبدل القيد الموجود. وإلا يبقى كما هو.</summary>
    public bool Regenerate { get; init; }
    /// <summary>نمط سند يومية تُسجّل فيه القيود. وتركه يعني قيوداً بلا سند.</summary>
    public Guid? VoucherTypeId { get; init; }
    /// <summary>بيان القيد. إذا لم يُرسل فهو ملاحظات البطاقة.</summary>
    public string? Notes { get; init; }
    /// <summary>بيان السطر المدين، ويضاف إليه اسم الشهر. إذا لم يُرسل فهو اسم البطاقة.</summary>
    public string? DebitNotes { get; init; }
    /// <summary>بيان السطر الدائن، ويضاف إليه اسم الشهر. إذا لم يُرسل فهو اسم البطاقة.</summary>
    public string? CreditNotes { get; init; }
    /// <summary>أسماء الأشهر العربية: يناير بدل كانون الثاني.</summary>
    public bool UseWesternMonths { get; init; }
}

public sealed record AllotmentMonthResult(
    DateTime Month, AllotmentMonthStatus Status, Guid EntryId, int EntryNumber, IReadOnlyList<DomainWarning> Warnings);
