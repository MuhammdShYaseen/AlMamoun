namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>ما يلزم تقارير الزبائن من بطاقة الزبون وحسابه.</summary>
public sealed record ReportCustomer(
    Guid Id, int Number, string Name, Guid AccountId, string AccountCode, string AccountName, string Phone, string Mobile, string Email, string Address, string Area,
    string City, string Country, string Notes, decimal GpsX, decimal GpsY);

// ── الأرصدة ──────────────────────────────────────────────────────────────────

/// <summary>أرصدة الزبائن. إذا أُرسلت From ظهر الرصيد السابق وحده، والرصيد النهائي يشمله دائماً.</summary>
public sealed record CustomerBalancesFilter : EntryReportFilter
{
    public Guid? CustomerId { get; init; }
    /// <summary>زبائن هذا الحساب وما تحته.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>شرط زبائن محفوظ.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>عملة حساب الزبون.</summary>
    public Guid? AccountCurrencyId { get; init; }
    /// <summary>جزء من ملاحظات بطاقة الزبون.</summary>
    public string? CardNotesContain { get; init; }
    public string? CardNotesExclude { get; init; }

    public BalanceSide Side { get; init; }
    /// <summary>مقدار الرصيد في أي جهة، والحدّان داخلان.</summary>
    public decimal? AmountFrom { get; init; }
    public decimal? AmountTo { get; init; }
    /// <summary>من تجاوز رصيده سقف حسابه.</summary>
    public bool OverLimitOnly { get; init; }
    /// <summary>من ليس لحسابه سقف.</summary>
    public bool WithoutLimitOnly { get; init; }
    /// <summary>من تحرك ورصيده صفر.</summary>
    public bool ShowBalanced { get; init; }
    /// <summary>من لا حركة له أبداً.</summary>
    public bool ShowEmpty { get; init; }

    /// <summary>سطر لكل مركز كلفة. السقف لرصيد الزبون كله، فلا يُعرض معه.</summary>
    public bool PerCostCenter { get; init; }
    /// <summary>آخر مدين وآخر دائن وآخر سند قبض.</summary>
    public bool WithLastMovements { get; init; }
    public CustomerOrder Order { get; init; }
}

/// <param name="CostCenterId">null إذا لم يُطلب التفصيل حسب المراكز.</param>
/// <param name="Debit">في المدة.</param>
/// <param name="Limit">سقف الحساب بعملة التقرير، أو null إذا لم يكن له سقف.</param>
/// <param name="OverLimit">ما زاد على السقف، أو صفر.</param>
/// <param name="LastPayment">آخر دائن من سند.</param>
public sealed record CustomerBalanceRow(
    ReportCustomer Customer, Guid? CostCenterId, string? CostCenterName, decimal PreviousBalance, decimal Debit, decimal Credit, decimal? Limit, decimal OverLimit,
    LastMovement? LastDebit, LastMovement? LastCredit, LastMovement? LastPayment)
{
    /// <summary>موجب إذا كان الزبون مديناً لنا.</summary>
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <summary>المجاميع لا تكرر الحساب الذي له أكثر من زبون.</summary>
public sealed record CustomerBalancesReport(
    IReadOnlyList<CustomerBalanceRow> Rows, decimal PreviousBalance, decimal Debit, decimal Credit, decimal DebitBalances, decimal CreditBalances);

// ── نسب التحصيل ──────────────────────────────────────────────────────────────

/// <summary>ما حُصّل من كل حساب مقابل ما استحق عليه. To إذا لم تُرسل فاليوم.</summary>
public sealed record CollectionRatesFilter : EntryReportFilter
{
    public Guid? AccountId { get; init; }
    /// <summary>كل الحسابات، لا حسابات الزبائن وحدها.</summary>
    public bool AllAccounts { get; init; }
    public Guid? CustomerConditionId { get; init; }
    /// <summary>true لنسبة التحصيل: الدائن من المدين. و false لنسبة السداد: المدين من الدائن.</summary>
    public bool IsReceivable { get; init; } = true;
    /// <summary>يُضاف الرصيد السابق إلى ما يُستحق تحصيله.</summary>
    public bool WithPrevious { get; init; }
    /// <summary>خانة لكل فترة. تلزمه From.</summary>
    public ReportPeriod? Period { get; init; }
    /// <summary>بدايات فترات يحددها المستخدم، بدل Period.</summary>
    public IReadOnlyList<DateTime>? PeriodStarts { get; init; }
    /// <summary>الحسابات الرئيسية أيضاً بمجموع ما تحتها.</summary>
    public bool WithParents { get; init; }
    /// <summary>عدد مستويات الشجرة. 0 لكلها.</summary>
    public int MaxLevel { get; init; }
    public bool ShowEmpty { get; init; }
    public bool WithLastMovements { get; init; }
}

/// <param name="Rate">من مئة، أو null إذا لم يكن هناك ما يُحصَّل. مع WithPrevious تدخل فيه كل الأرصدة التي قبل الفترة.</param>
public sealed record CollectionCell(decimal Debit, decimal Credit, decimal? Rate);

/// <param name="PreviousBalance">الرصيد قبل المدة: موجب للمدين.</param>
/// <param name="Cells">خانة لكل فترة، أو خانة واحدة للمدة كلها.</param>
/// <param name="Rate">نسبة المدة كلها.</param>
public sealed record CollectionRow(
    Guid AccountId, string Code, string Name, Guid ParentId, int Level, bool IsLeaf, Guid CustomerId, string CustomerName, decimal PreviousBalance,
    IReadOnlyList<CollectionCell> Cells, decimal Debit, decimal Credit, decimal? Rate, LastMovement? LastDebit, LastMovement? LastCredit, LastMovement? LastPayment)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <param name="Rate">نسبة المجموع، لا متوسط النسب.</param>
public sealed record CollectionReport(
    IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<CollectionRow> Rows, decimal PreviousBalance, decimal Debit, decimal Credit, decimal? Rate);

// ── الراكدون والجدد ──────────────────────────────────────────────────────────

/// <summary>
/// الزبائن الذين لم يتحركوا في المدة. شروط المادة والمستودع والنمط وغيرها تحدد أي الفواتير تُعد حركة، والسندات والقيود اليدوية والأوراق حركة دائماً.
/// الرصيد لكل الأيام.
/// </summary>
public sealed record IdleCustomersFilter : StockReportFilter
{
    /// <summary>أنماط السندات والأوراق التي تُعد حركة. القيود اليدوية نمطها 00000000-0000-0000-0000-000000000000. إذا لم تُرسل فكلها.</summary>
    public IReadOnlyList<Guid>? EntryTypeIds { get; init; }
    /// <summary>من رصيده صفر وله حركة خارج المدة.</summary>
    public bool ShowBalanced { get; init; }
    /// <summary>من لا حركة له أبداً.</summary>
    public bool ShowEmpty { get; init; }
}

/// <param name="Balance">من كل القيود المرحّلة بعملة التقرير.</param>
public sealed record IdleCustomerRow(ReportCustomer Customer, decimal Balance, LastMovement? LastDebit, LastMovement? LastCredit, LastMovement? LastPayment);

/// <summary>الزبائن الذين أول حركة لهم في المدة: فاتورة أو قيد. From مطلوبة.</summary>
public sealed record NewCustomersFilter
{
    public DateTime? From { get; init; }
    /// <summary>إذا لم تُرسل فاليوم.</summary>
    public DateTime? To { get; init; }
    public EntryPosting Posting { get; init; }
    public Guid? AccountId { get; init; }
    public Guid? CustomerConditionId { get; init; }
    /// <summary>يشمل ما تحته. معه تُنظر الحركات على المركز وحدها.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    /// <summary>كل مركز كلفة وحده: من هو جديد على المركز ولو كان له تعامل قبله.</summary>
    public bool PerCostCenter { get; init; }
}

public sealed record NewCustomerRow(ReportCustomer Customer, Guid? CostCenterId, string? CostCenterName, DateTime FirstMove);

// ── الحركة حسب السندات ───────────────────────────────────────────────────────

/// <summary>صافي ما على الزبائن من كل نمط سندات وأوراق. الأوراق خانة لإصدارها وخانة لكل عملية.</summary>
public sealed record CustomerActivityFilter : EntryReportFilter
{
    public Guid? CustomerId { get; init; }
    public Guid? AccountId { get; init; }
    public Guid? CustomerConditionId { get; init; }
    /// <summary>سطر لكل قيمة في هذا الحقل، مثل المدينة. إذا لم يُرسل فسطر لكل زبون.</summary>
    public CustomerField? GroupBy { get; init; }
    /// <summary>قيود الفواتير أيضاً، فيساوي المجموع حركة الحساب في المدة.</summary>
    public bool WithBills { get; init; }
}

/// <param name="TypeId">Guid.Empty للقيود اليدوية.</param>
/// <param name="Source">نوع المستند، ويميّز إصدار الورقة من قبضها.</param>
public sealed record ActivityColumn(Guid TypeId, JournalEntrySourceType Source, string Name);

/// <param name="Count">عدد أسطر القيود.</param>
public sealed record ActivityCell(decimal Debit, decimal Credit, int Count)
{
    public decimal Net => Debit - Credit;
}

/// <param name="Customer">null إذا كان التجميع حسب حقل.</param>
/// <param name="Key">قيمة الحقل، أو اسم الزبون.</param>
/// <param name="Cells">بترتيب الأعمدة نفسه.</param>
public sealed record CustomerActivityRow(ReportCustomer? Customer, string Key, IReadOnlyList<ActivityCell> Cells)
{
    public decimal Net => Cells.Sum(c => c.Net);
}

public sealed record CustomerActivityReport(IReadOnlyList<ActivityColumn> Columns, IReadOnlyList<CustomerActivityRow> Rows, IReadOnlyList<ActivityCell> Totals);

// ── ملخص الاستحقاق ───────────────────────────────────────────────────────────

/// <summary>ما يستحق على الزبائن ولهم في كل فترة: باقي الفواتير، والأوراق التي لم تنته. From و To مطلوبتان، على تاريخ الاستحقاق.</summary>
public sealed record CustomerDuesFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public ReportPeriod Period { get; init; } = ReportPeriod.Monthly;
    public Guid? AccountId { get; init; }
    public Guid? CustomerConditionId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    public IReadOnlyList<Guid>? ChequeTypeIds { get; init; }
    public Guid? CurrencyId { get; init; }
    /// <summary>الورقة المظهّرة تُعد مقبوضة.</summary>
    public bool EndorsedAreReceived { get; init; }
    /// <summary>الورقة المخصومة تُعد مقبوضة.</summary>
    public bool DiscountedAreReceived { get; init; }
    /// <summary>دون أوراق الدفع التي لم تُسلّم.</summary>
    public bool HideUndelivered { get; init; }
}

/// <summary>الفواتير والأوراق منفصلة، لأن الورقة قد تكون سداداً لفاتورة لم تُربط بها بعد.</summary>
/// <param name="Bills">باقي الفواتير: موجب للمستحق لنا.</param>
/// <param name="ReceivedCheques">أوراق القبض التي لم تُقبض.</param>
/// <param name="PaidCheques">أوراق الدفع التي لم تُدفع.</param>
public sealed record DuesCell(decimal Bills, decimal ReceivedCheques, decimal PaidCheques);

/// <param name="Cells">بترتيب الفترات نفسه.</param>
public sealed record CustomerDuesRow(
    Guid AccountId, string AccountCode, string AccountName, Guid CustomerId, string CustomerName, IReadOnlyList<DuesCell> Cells, DuesCell Total);

public sealed record CustomerDuesReport(IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<CustomerDuesRow> Rows, IReadOnlyList<DuesCell> Totals);
