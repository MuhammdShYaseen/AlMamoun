using AlMamoun.Kernel.Enums;

namespace AlMamoun.Contracts.DTOs.JournalEntries;

/// <summary>سطر قيد أو سند. إما مدين أو دائن، بعملة السطر.</summary>
public sealed record EntryLineRequest
{
    public required Guid AccountId { get; init; }
    public decimal Debit { get; init; }
    public decimal Credit { get; init; }
    public string? Notes { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>
    /// الحساب المقابل. إذا لم يُرسل يُستنتج عند الترحيل حين يكون واضحاً.
    /// والترحيل يستبدل المرسل أيضاً إذا كان في الجهة الأخرى سطر واحد بالمبلغ نفسه.
    /// </summary>
    public Guid? ContraAccountId { get; init; }
    /// <summary>إذا لم يُرسل فهو تاريخ المستند.</summary>
    public DateTime? Date { get; init; }
    /// <summary>إذا لم تُرسل فهي عملة المستند.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>إذا لم يُرسل فهو سعر المستند، أو سعر عملة السطر بتاريخه إذا كانت مختلفة.</summary>
    public decimal? CurrencyRate { get; init; }
    /// <summary>الفئة: نص حر للتصنيف في التقارير.</summary>
    public string? Class { get; init; }
    /// <summary>رقم المندوب.</summary>
    public int? VendorNumber { get; init; }
    /// <summary>رقم البائع.</summary>
    public int? SalesmanNumber { get; init; }
    /// <summary>القيمة المضافة. تُحفظ مع السطر للعرض، أما ضريبة السند فتُحسب من نسبة الحساب.</summary>
    public decimal? AddedValue { get; init; }
}

/// <summary>قيد يومية يدوي.</summary>
public sealed record JournalEntryRequest
{
    public required DateTime Date { get; init; }
    public required IReadOnlyList<EntryLineRequest> Lines { get; init; }
    /// <summary>إذا لم يُرسل يأخذ القيد الجديد الرقم التالي، ويبقى للقيد المعدّل رقمه.</summary>
    public int? Number { get; init; }
    public string? Notes { get; init; }
    /// <summary>إذا لم تُرسل فهي العملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>إذا لم يُرسل يؤخذ سعر العملة بتاريخ القيد.</summary>
    public decimal? CurrencyRate { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>مستوى السرية.</summary>
    public int? Security { get; init; }
    /// <summary>الترحيل يحدّث أرصدة الحسابات.</summary>
    public bool Post { get; init; } = true;
}

/// <summary>تعديل البيان وحده، في القيد المرحّل وغير المرحّل. ما لا يُرسل يبقى كما هو.</summary>
public sealed record EntryNotesRequest
{
    public string? Notes { get; init; }
    public IReadOnlyList<EntryLineNotes>? Lines { get; init; }
}

public sealed record EntryLineNotes(Guid LineId, string Notes);

/// <summary>اختيار القيود في القائمة. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public sealed record JournalEntryFilter
{
    public IReadOnlyList<int>? Numbers { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public bool? IsPosted { get; init; }
    /// <summary>نوع المستند الذي ولّد القيد، أو None للقيود اليدوية.</summary>
    public JournalEntrySourceType? SourceType { get; init; }
    /// <summary>نمط السند أو الفاتورة أو الورقة المالية.</summary>
    public Guid? TypeId { get; init; }
    public Guid? BranchId { get; init; }
    public Guid? CurrencyId { get; init; }
    /// <summary>القيود التي فيها سطر على الحساب أو على أحد أبنائه أو فروعه.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>القيود التي فيها سطر على مركز الكلفة أو على أحد أبنائه. مع AccountId يجب أن يجتمعا في سطر واحد.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>كامل فئة أحد الأسطر.</summary>
    public string? Class { get; init; }
    /// <summary>مجموع القيد بالعملة الأساسية.</summary>
    public decimal? AmountFrom { get; init; }
    public decimal? AmountTo { get; init; }
    /// <summary>جزء من بيان القيد أو من بيان أحد أسطره.</summary>
    public string? Search { get; init; }
    /// <summary>شرط سندات محفوظ: قيود السندات التي تحققه، ومنها ما كان على حقولها الإضافية. يُطبَّق مع بقية الشروط.</summary>
    public Guid? ConditionId { get; init; }
}

public sealed record EntryLineResponse
{
    public required Guid Id { get; init; }
    public required int Number { get; init; }
    public required DateTime Date { get; init; }
    public required Guid AccountId { get; init; }
    public required string AccountCode { get; init; }
    public required string AccountName { get; init; }
    public required decimal Debit { get; init; }
    public required decimal Credit { get; init; }
    public required string Notes { get; init; }
    public required Guid CurrencyId { get; init; }
    public required decimal CurrencyRate { get; init; }
    public required Guid CostCenterId { get; init; }
    public required Guid ContraAccountId { get; init; }
    public required string Class { get; init; }
    public required int VendorNumber { get; init; }
    public required int SalesmanNumber { get; init; }
    public required decimal AddedValue { get; init; }
}

/// <summary>المبالغ بالعملة الأساسية. اقسم مبلغ السطر على CurrencyRate فيه لتحصل عليه بعملته.</summary>
public sealed record JournalEntryResponse
{
    public required Guid Id { get; init; }
    public required int Number { get; init; }
    public required DateTime Date { get; init; }
    public required string Notes { get; init; }
    public required decimal Debit { get; init; }
    public required decimal Credit { get; init; }
    public required bool IsPosted { get; init; }
    /// <summary>أول مرة رُحّل فيها القيد، أو null إذا لم يُرحّل بعد.</summary>
    public required DateTime? PostedDate { get; init; }
    public required bool IsPrinted { get; init; }
    public required Guid CurrencyId { get; init; }
    public required decimal CurrencyRate { get; init; }
    public required Guid BranchId { get; init; }
    public required int Security { get; init; }
    /// <summary>نمط المستند الذي ولّد القيد.</summary>
    public required Guid TypeId { get; init; }
    /// <summary>المستند الذي ولّد القيد، أو Guid.Empty للقيد اليدوي.</summary>
    public required Guid SourceId { get; init; }
    /// <summary>None للقيد اليدوي.</summary>
    public required JournalEntrySourceType SourceType { get; init; }
    public required int SourceNumber { get; init; }
    public required IReadOnlyList<EntryLineResponse> Lines { get; init; }
}

public sealed record JournalEntrySummary(
    Guid Id, int Number, DateTime Date, string Notes, decimal Debit, decimal Credit, bool IsPosted, bool IsPrinted,
    Guid SourceId, JournalEntrySourceType SourceType, int SourceNumber);
