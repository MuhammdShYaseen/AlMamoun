namespace AlMamoun.Contracts.DTOs.Accounts;

/// <summary>الحقل الذي لا يُرسل لا يقيّد النتيجة.</summary>
public sealed record ReconciliationFilter
{
    /// <summary>الحساب وما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>المركز نفسه. والمعرّف الفارغ لمطابقات الحساب كله، دون مطابقات المراكز.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>أول يوم وآخر يوم لتاريخ المطابقة CheckedToDate.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>عملة المبالغ في النتيجة. إذا لم تُرسل فعملة كل مطابقة.</summary>
    public Guid? CurrencyId { get; init; }
}

public sealed record ReconciliationRequest
{
    public required Guid AccountId { get; init; }
    /// <summary>لمطابقة ما سُجّل على مركز كلفة واحد فقط.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>آخر يوم يشمله الرصيد.</summary>
    public required DateTime CheckedToDate { get; init; }
    /// <summary>الرصيد الذي وافق عليه صاحب الحساب، بعملة CurrencyId. إذا لم يُرسل المدين ولا الدائن فرصيد الحساب في ذلك اليوم.</summary>
    public decimal? Debit { get; init; }
    public decimal? Credit { get; init; }
    /// <summary>إذا لم تُرسل فعملة الحساب.</summary>
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    /// <summary>يوم إجراء المطابقة. إذا لم يُرسل فاليوم.</summary>
    public DateTime? Date { get; init; }
    public string? Notes { get; init; }
}

/// <summary>الحقل الذي لا يُرسل يبقى كما هو. الحساب والمركز لا يتغيران.</summary>
public sealed record ReconciliationUpdateRequest
{
    public DateTime? CheckedToDate { get; init; }
    /// <summary>بعملة CurrencyId.</summary>
    public decimal? Debit { get; init; }
    public decimal? Credit { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public DateTime? Date { get; init; }
    public string? Notes { get; init; }
}

/// <param name="CurrencyId">عملة المبالغ كلها.</param>
/// <param name="ActualBalance">رصيد الحساب الآن حتى CheckedToDate من القيود المرحّلة. موجب للمدين وسالب للدائن.</param>
/// <param name="IsMatching">false إذا تغيّر الرصيد بعد المطابقة، أو سُجّل فيها رصيد مختلف. يُحسب بعملة المطابقة نفسها.</param>
public sealed record ReconciliationResponse(
    Guid Id, Guid AccountId, string AccountCode, string AccountName, Guid CostCenterId, DateTime CheckedToDate, DateTime Date, Guid UserId,
    string UserName, Guid CurrencyId, decimal CurrencyRate, decimal Debit, decimal Credit, decimal ActualBalance, bool IsMatching, string Notes)
{
    public decimal Balance => Debit - Credit;
}

/// <summary>الحقل الذي لا يُرسل لا يقيّد النتيجة.</summary>
public sealed record ReconciliationStatusFilter
{
    /// <summary>الحساب وما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>شرط زبائن محفوظ. معه لا تظهر إلا حسابات الزبائن.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>المدة التي يُبحث فيها عن آخر مطابقة.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>true لما طوبق في المدة، و false لما لم يُطابَق.</summary>
    public bool? IsReconciled { get; init; }
    public bool WithoutZeroBalances { get; init; }
    /// <summary>عملة الأرصدة. إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
}

/// <param name="Balance">الرصيد الحالي من كل القيود المرحّلة.</param>
/// <param name="Last">آخر مطابقة في المدة، أو null.</param>
public sealed record ReconciliationStatusRow(
    Guid AccountId, string AccountCode, string AccountName, Guid CustomerId, string CustomerName, decimal Balance, ReconciliationResponse? Last);
