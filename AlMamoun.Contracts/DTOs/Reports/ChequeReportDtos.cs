namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>اختيار الأوراق المالية. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public record ChequeReportFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public ChequeDirection? Direction { get; init; }
    /// <summary>الحالات الحالية.</summary>
    public IReadOnlyList<ChequeState>? States { get; init; }
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    /// <summary>حساب صاحب الورقة وما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>حسابات الزبائن وحدها.</summary>
    public bool CustomersOnly { get; init; }
    /// <summary>المركز وما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public Guid? BankId { get; init; }
    /// <summary>عملة الورقة.</summary>
    public Guid? ChequeCurrencyId { get; init; }
    /// <summary>عملة المبالغ في التقرير. إذا لم تُرسل فالأساسية.</summary>
    public Guid? CurrencyId { get; init; }
}

// ── الأوراق ──────────────────────────────────────────────────────────────────

public sealed record ChequePapersFilter : ChequeReportFilter
{
    /// <summary>التاريخ الذي تُطبَّق عليه المدة.</summary>
    public ChequeDateKind DateKind { get; init; }
    /// <summary>true للتي بقي منها شيء، و false للمنتهية والمعادة.</summary>
    public bool? IsOpen { get; init; }
    /// <summary>أول الرقم المكتوب على الورقة.</summary>
    public string? NumberStartsWith { get; init; }
    /// <summary>مدى الرقم المكتوب، للأوراق التي رقمها أرقام فقط.</summary>
    public long? NumberFrom { get; init; }
    public long? NumberTo { get; init; }
    public string? InternalFile { get; init; }
    public string? ExternalFile { get; init; }
    public DateTime? FileDate { get; init; }
    /// <summary>جزء من أحد بياني الورقة.</summary>
    public string? NotesContain { get; init; }
    /// <summary>الفاتورة التي دُفعت بها.</summary>
    public Guid? BillId { get; init; }
    /// <summary>مجموع لكل قيمة، مع الأوراق نفسها.</summary>
    public ChequeGrouping? GroupBy { get; init; }
}

/// <summary>ورقة بعملة التقرير.</summary>
/// <param name="StateDate">تاريخ وصولها إلى حالتها الحالية.</param>
/// <param name="Realized">ما قُبض أو دُفع.</param>
/// <param name="Remaining">ما لم يُقبض أو يُدفع بعد.</param>
/// <param name="Returned">ما أُعيد إلى صاحبها.</param>
/// <param name="OwnValue">القيمة بعملة الورقة.</param>
/// <param name="LastEvent">آخر عملية: تميّز التي عادت إلى المحفظة من التي لم تتحرك.</param>
public sealed record ChequePaperRow(
    Guid Id, int Number, string ChequeNumber, Guid TypeId, string TypeName, ChequeDirection Direction, ChequeState State, DateTime? StateDate, ChequeEvent? LastEvent,
    DateTime Date, DateTime DueDate, Guid AccountId, string AccountCode, string AccountName, Guid CustomerId, string CustomerName, Guid PortfolioAccountId,
    string PortfolioAccountName, Guid BankId, string BankName, Guid CostCenterId, string CostCenterName, Guid BranchId, Guid CurrencyId, string CurrencyCode, decimal OwnValue,
    decimal Value, decimal Realized, decimal Remaining, decimal Returned, string IssuerName, string InternalNumber, string InternalFile, string ExternalFile, DateTime? FileDate,
    Guid BillId, string Notes);

/// <param name="Id">معرّف البطاقة، أو Guid.Empty للنصوص والتواريخ.</param>
public sealed record ChequePaperGroup(Guid Id, string Name, int Count, decimal Received, decimal Paid, decimal Realized, decimal Remaining, decimal Returned);

/// <param name="Totals">مجموع كل اتجاه.</param>
public sealed record ChequePapersReport(IReadOnlyList<ChequePaperRow> Rows, IReadOnlyList<ChequePaperGroup> Groups, IReadOnlyList<ChequePaperGroup> Totals);

// ── الاستحقاق ────────────────────────────────────────────────────────────────

/// <summary>الأوراق التي لم تنته حسب فترات استحقاقها. From و To مطلوبتان. ما استحق قبل From يأتي في Overdue.</summary>
public sealed record ChequeDuesFilter : ChequeReportFilter
{
    public ReportPeriod Period { get; init; } = ReportPeriod.Monthly;
    /// <summary>بدايات فترات يحددها المستخدم، بدل Period.</summary>
    public IReadOnlyList<DateTime>? PeriodStarts { get; init; }
    /// <summary>الفترات التي لا ورقة فيها.</summary>
    public bool ShowEmpty { get; init; }
}

/// <param name="Collected">ما قُبض من أوراق القبض التي لم تنته.</param>
/// <param name="PaidValue">ما دُفع من أوراق الدفع التي لم تنته.</param>
public sealed record ChequeDuesCell(int Count, decimal Receivable, decimal Collected, decimal Payable, decimal PaidValue)
{
    /// <summary>الباقي لنا ناقص الباقي علينا.</summary>
    public decimal Balance => Receivable - Collected - (Payable - PaidValue);
}

public sealed record ChequeDuesType(Guid TypeId, string TypeName, ChequeDuesCell Total);

/// <param name="Cumulative">مجموع الأرصدة حتى نهاية الفترة، دون Overdue.</param>
public sealed record ChequeDuesPeriod(int Number, DateTime Start, DateTime End, ChequeDuesCell Total, decimal Cumulative, IReadOnlyList<ChequeDuesType> ByType);

public sealed record ChequeDuesReport(IReadOnlyList<ChequeDuesPeriod> Periods, ChequeDuesCell Total, IReadOnlyList<ChequeDuesType> ByType, ChequeDuesCell Overdue);

// ── العمليات ─────────────────────────────────────────────────────────────────

/// <summary>العمليات التي جرت على الأوراق. المدة على تاريخ العملية.</summary>
public sealed record ChequeMovesFilter : ChequeReportFilter
{
    /// <summary>كل العمليات إذا لم تُرسل، ومنها الإصدار والتعديل.</summary>
    public IReadOnlyList<ChequeEvent>? Events { get; init; }
    /// <summary>عمليات ورقة واحدة.</summary>
    public Guid? ChequeId { get; init; }
    /// <summary>التي لها قيد أو التي ليس لها.</summary>
    public bool? HasEntry { get; init; }
}

/// <param name="State">حالة الورقة بعد العملية.</param>
/// <param name="CurrencyRate">سعر عملة الورقة في العملية.</param>
/// <param name="ExchangeDifference">بعملة التقرير: موجب للربح.</param>
public sealed record ChequeMoveRow(
    Guid ChequeId, int Order, int Number, string ChequeNumber, Guid TypeId, string TypeName, ChequeDirection Direction, Guid AccountId, string AccountName, ChequeEvent Event,
    ChequeState State, DateTime Date, decimal Value, Guid CurrencyId, string CurrencyCode, decimal CurrencyRate, decimal OwnValue, decimal ExchangeDifference,
    Guid DebitAccountId, string DebitAccountName, Guid CreditAccountId, string CreditAccountName, Guid EntryId, int EntryNumber);

public sealed record ChequeMoveTotal(ChequeEvent Event, ChequeDirection Direction, int Count, decimal Value, decimal ExchangeDifference);

public sealed record ChequeMovesReport(IReadOnlyList<ChequeMoveRow> Rows, IReadOnlyList<ChequeMoveTotal> Totals);

// ── مطابقة المحافظ ───────────────────────────────────────────────────────────

/// <summary>ما في حساب من أوراق في مرحلة واحدة.</summary>
/// <param name="Amount">موجب للمدين وسالب للدائن.</param>
public sealed record PortfolioPart(ChequeAccountKind Kind, int Count, decimal Amount);

/// <param name="Expected">مجموع الأوراق التي يجب أن تكون فيه.</param>
/// <param name="Balance">رصيده من كل القيود، المرحّلة وغيرها.</param>
/// <param name="ManualEntries">منه ما جاء من قيود ليست لأوراق مالية، وهي أول ما يُبحث فيه عن الفرق.</param>
public sealed record PortfolioAccountRow(Guid AccountId, string Code, string Name, IReadOnlyList<PortfolioPart> Parts, decimal Expected, decimal Balance, decimal ManualEntries)
{
    public decimal Difference => Expected - Balance;
}

/// <summary>بالعملة الأساسية.</summary>
public sealed record PortfolioCheckReport(DateTime Date, IReadOnlyList<PortfolioAccountRow> Accounts, IReadOnlyList<PortfolioPart> Totals, decimal Difference);

// ── التنبيه ──────────────────────────────────────────────────────────────────

/// <summary>الأوراق التي لم تنته وتستحق حتى بعد Days يوماً من اليوم، ومنها المتأخرة.</summary>
public sealed record AccruedChequesFilter
{
    public int Days { get; init; }
    public ChequeDirection? Direction { get; init; }
    /// <summary>للتنبيه بعدد أيام مختلف لكل حالة، يُرسل طلب لكل منها.</summary>
    public IReadOnlyList<ChequeState>? States { get; init; }
    public bool PerType { get; init; }
}

/// <param name="Overdue">عدد التي فات استحقاقها.</param>
/// <param name="Remaining">بالعملة الأساسية.</param>
public sealed record AccruedChequesRow(ChequeDirection Direction, ChequeState State, Guid? TypeId, string? TypeName, int Count, int Overdue, decimal Remaining);
