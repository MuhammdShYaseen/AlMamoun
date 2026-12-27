namespace AlMamoun.Contracts.DTOs.Payments;

/// <summary>ديون حساب أو دفعاته. الحقل الذي لا يُرسل لا يقيّد النتيجة.</summary>
public sealed record DebtLineFilter
{
    /// <summary>الحساب وما تحته، أو حسابات الحساب التجميعي.</summary>
    public required Guid AccountId { get; init; }
    /// <summary>true للأسطر المدينة، و false للدائنة. ديون الزبائن مدينة ودفعاتهم دائنة، والموردون بالعكس.</summary>
    public bool? IsDebit { get; init; }
    /// <summary>إذا لم تُرسل فما لم يُربط كله: Open وPartial.</summary>
    public IReadOnlyList<SettlementState>? States { get; init; }
    /// <summary>تاريخ السطر.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>المركز وما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>نمط الفاتورة أو السند أو الورقة المالية.</summary>
    public Guid? TypeId { get; init; }
    public bool? IsPosted { get; init; }
    /// <summary>عملة المبالغ في النتيجة. إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
}

/// <summary>سطر قيد، وما رُبط منه وما بقي.</summary>
/// <param name="DueDate">من شروط دفع الفاتورة، أو أقرب استحقاق للورقة المالية التي لم تُقبض.</param>
/// <param name="SourceId">المستند الذي ولّد القيد، أو فارغ للقيد اليدوي.</param>
public sealed record DebtLineResponse(
    Guid LineId, Guid EntryId, int EntryNumber, DateTime Date, DateTime? DueDate, Guid AccountId, string AccountCode, string AccountName, bool IsDebit,
    decimal Amount, decimal Settled, SettlementState State, bool IsPosted, JournalEntrySourceType SourceType, Guid SourceId, int SourceNumber,
    Guid ContraAccountId, Guid CostCenterId, Guid BranchId, string Class, string Notes)
{
    public decimal Remaining => Amount - Settled;
}

/// <summary>ربط بين دين ودفعة. المبالغ بالعملة الأساسية.</summary>
/// <param name="Value">ما سُدّد من الدين بسعر الدين. اقسمه على CurrencyRate لتحصل عليه بعملة الحساب.</param>
/// <param name="PaymentValue">ما أُخذ من الدفعة بسعر الدفعة. يختلف عن Value إذا تغيّر سعر العملة بينهما.</param>
/// <param name="Debt">null إذا كان دفعة طلبية، أو حُذف قيده.</param>
public sealed record SettlementResponse(
    Guid Id, decimal Value, decimal PaymentValue, Guid CurrencyId, decimal CurrencyRate, decimal PaymentCurrencyRate, DebtLineResponse? Debt,
    DebtLineResponse? Payment);

public sealed record SettlementRequest
{
    public required Guid DebtLineId { get; init; }
    /// <summary>سطر على الحساب نفسه في الجهة المقابلة.</summary>
    public required Guid PaymentLineId { get; init; }
    /// <summary>بعملة الحساب. إذا لم يُرسل فأكبر مبلغ ممكن.</summary>
    public decimal? Value { get; init; }
}

public sealed record AutoSettlementRequest
{
    /// <summary>الحساب وما تحته. كل حساب يُربط وحده.</summary>
    public required Guid AccountId { get; init; }
    /// <summary>جهة الديون: true للزبائن، و false للموردين.</summary>
    public bool IsDebit { get; init; } = true;
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public Guid? CostCenterId { get; init; }
}

public sealed record AutoSettlementResult(int Count, decimal Value);

/// <summary>ما على الفاتورة وما سُدّد منها. المبالغ بالعملة الأساسية.</summary>
/// <param name="Due">ما سجّله قيدها على حساب الزبون بعد حسمياتها ودفعتها الأولى. صفر إذا لم يكن لها قيد.</param>
/// <param name="Settled">ما رُبط بها من مستندات أخرى.</param>
/// <param name="Lines">أسطر الزبون في قيدها، لربط الدفعات بها.</param>
public sealed record BillPaymentsResponse(
    Guid BillId, int BillNumber, Guid AccountId, bool HasEntry, decimal NetTotal, decimal FirstPayment, decimal Due, decimal Settled,
    IReadOnlyList<DebtLineResponse> Lines, IReadOnlyList<SettlementResponse> Settlements)
{
    public decimal Remaining => Due - Settled;
}
