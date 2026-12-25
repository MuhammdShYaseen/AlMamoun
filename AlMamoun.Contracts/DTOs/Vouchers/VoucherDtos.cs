using AlMamoun.Contracts.DTOs.JournalEntries;

namespace AlMamoun.Contracts.DTOs.Vouchers;

/// <summary>سند قبض أو دفع أو يومية.</summary>
public sealed record VoucherRequest
{
    public required Guid TypeId { get; init; }
    public required DateTime Date { get; init; }
    /// <summary>الأسطر دون الحساب الرئيسي، لأن سطوره تُضاف آلياً. المقبوض من زبون دائن، والمدفوع لمورد مدين.</summary>
    public required IReadOnlyList<EntryLineRequest> Lines { get; init; }
    /// <summary>إذا لم يُرسل يأخذ السند الجديد الرقم التالي في نمطه، ويبقى للسند المعدّل رقمه.</summary>
    public int? Number { get; init; }
    /// <summary>الحساب الرئيسي، مثل الصندوق. إذا لم يُرسل يؤخذ حساب النمط الافتراضي.</summary>
    public Guid? AccountId { get; init; }
    public string? Notes { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>مستوى السرية.</summary>
    public int? Security { get; init; }
    /// <summary>قيم الحقول الإضافية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

/// <summary>اختيار السندات في القائمة. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public sealed record VoucherFilter
{
    public Guid? TypeId { get; init; }
    public IReadOnlyList<int>? Numbers { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public Guid? BranchId { get; init; }
    public Guid? CurrencyId { get; init; }
    public bool? IsPosted { get; init; }
    /// <summary>السندات التي فيها سطر على الحساب أو على أحد أبنائه، ومنها الحساب الرئيسي.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>السندات التي فيها سطر على مركز الكلفة أو على أحد أبنائه. مع AccountId يجب أن يجتمعا في سطر واحد.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>كامل فئة أحد الأسطر.</summary>
    public string? Class { get; init; }
    /// <summary>مجموع السند بالعملة الأساسية.</summary>
    public decimal? AmountFrom { get; init; }
    public decimal? AmountTo { get; init; }
    /// <summary>جزء من بيان السند أو من بيان أحد أسطره.</summary>
    public string? Search { get; init; }
    /// <summary>شرط سندات محفوظ. يُطبَّق مع بقية الشروط.</summary>
    public Guid? ConditionId { get; init; }
}

/// <summary>الأسطر في قيد السند: IJournalEntryService.GetAsync(EntryId).</summary>
/// <param name="EntryId">قيد السند، أو Guid.Empty إذا لم يكن له قيد.</param>
/// <param name="Total">مجموع القيد بالعملة الأساسية.</param>
public sealed record VoucherResponse(
    Guid Id, int Number, DateTime Date, Guid TypeId, string TypeName, Guid AccountId, string Notes,
    Guid CurrencyId, decimal CurrencyRate, Guid BranchId, int Security,
    Guid EntryId, int EntryNumber, decimal Total, bool IsPosted)
{
    /// <summary>الحقول الإضافية. تُقرأ مع السند الواحد، لا مع القائمة.</summary>
    public IReadOnlyList<CustomFieldValueResponse> CustomFields { get; init; } = [];
}
