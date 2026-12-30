namespace AlMamoun.Contracts.DTOs.Accounts;

/// <summary>الحقل الذي لا يُرسل لا يقيّد النتيجة.</summary>
public sealed record DebtAgeFilter
{
    /// <summary>الحساب وما تحته. كل حساب يُحسب وحده.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>المركز وما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>أنماط المستندات التي تدخل في الحساب، ديوناً ودفعات. القيود اليدوية نمطها 00000000-0000-0000-0000-000000000000.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    public bool CustomersOnly { get; init; }
    /// <summary>شرط زبائن محفوظ. معه لا تظهر إلا حسابات الزبائن.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>true لما لنا، و false لما علينا.</summary>
    public bool? IsReceivable { get; init; }
    /// <summary>تُحسب الأعمار في هذا اليوم مما سُجّل حتى نهايته. إذا لم يُرسل فاليوم.</summary>
    public DateTime? Until { get; init; }
    /// <summary>عدد الفترات. الأخيرة تشمل كل ما هو أقدم.</summary>
    public int PeriodCount { get; init; } = 4;
    /// <summary>طول الفترة بالأيام.</summary>
    public int PeriodDays { get; init; } = 30;
    /// <summary>يحسب كل مركز كلفة وحده: دفعة مركز لا تسدّد دين مركز آخر.</summary>
    public bool ByCostCenter { get; init; }
    /// <summary>مع الديون التي يتكون منها كل رصيد.</summary>
    public bool WithDebts { get; init; }
    /// <summary>عملة المبالغ في النتيجة. إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
}

/// <param name="CostCenterId">null إذا لم يُطلب التفصيل حسب المراكز.</param>
/// <param name="Periods">الباقي في كل فترة، الأحدث أولاً. مجموعها Balance.</param>
/// <param name="Debts">الأقدم أولاً. فارغة إذا لم تُطلب.</param>
public sealed record DebtAgeRow(
    Guid AccountId, string AccountCode, string AccountName, Guid CustomerId, string CustomerName, Guid? CostCenterId, string? CostCenterName,
    bool IsReceivable, decimal Balance, IReadOnlyList<decimal> Periods, IReadOnlyList<DebtAgeItem> Debts);

/// <summary>دين لم يُسدَّد كله.</summary>
/// <param name="IsTransferred">جزء من رصيد افتتاحي، وتاريخه من الملف السابق.</param>
/// <param name="SourceId">المستند الذي ولّد القيد، أو فارغ للقيد اليدوي.</param>
public sealed record DebtAgeItem(
    Guid LineId, Guid EntryId, int EntryNumber, DateTime Date, int Age, decimal Amount, decimal Remaining, bool IsTransferred, Guid CostCenterId,
    JournalEntrySourceType SourceType, Guid SourceId, int SourceNumber, string Notes);
