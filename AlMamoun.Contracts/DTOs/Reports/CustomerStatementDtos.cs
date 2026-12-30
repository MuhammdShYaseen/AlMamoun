namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>
/// كشف حساب زبون أو عدة زبائن. معه كل خيارات دفتر الأستاذ، ومنها البدء من آخر مطابقة. قيود الفاتورة الواحدة تُجمع في سطر،
/// فتظهر قيمتها مدينة ودفعتها الأولى دائنة.
/// </summary>
public sealed record CustomerStatementFilter : LedgerFilter
{
    public Guid? CustomerId { get; init; }
    /// <summary>زبائن هذا الحساب وما تحته.</summary>
    public Guid? AccountId { get; init; }
    public Guid? CustomerConditionId { get; init; }

    /// <summary>أقلام كل فاتورة.</summary>
    public bool WithItems { get; init; }
    /// <summary>وحدة كميات الأقلام.</summary>
    public ReportUnit Unit { get; init; } = ReportUnit.Billed;
    /// <summary>الفواتير التي لم تُسجّل على حساب الزبون، كالنقدية: مدينها يساوي دائنها فلا تغيّر الرصيد.</summary>
    public bool WithCashBills { get; init; }

    /// <summary>الأوراق التي لم تنته حتى To حسب استحقاقها، لا حسب تاريخها.</summary>
    public bool ChequesByDueDate { get; init; }
    /// <summary>الورقة المظهّرة تُعد مقبوضة.</summary>
    public bool EndorsedAreReceived { get; init; }
    /// <summary>الورقة المخصومة تُعد مقبوضة.</summary>
    public bool DiscountedAreReceived { get; init; }
    /// <summary>دون أوراق الدفع التي لم تُسلّم.</summary>
    public bool HideUndelivered { get; init; }

    /// <summary>عدد فترات أعمار الدين. 0 دون أعمار.</summary>
    public int AgePeriodCount { get; init; }
    public int AgePeriodDays { get; init; } = 30;
}

/// <summary>سطر في كشف الحساب: فاتورة، أو سطر من سند أو ورقة أو قيد يدوي.</summary>
/// <param name="EntryId">Guid.Empty للفاتورة التي لم تُسجّل على حساب الزبون.</param>
/// <param name="Balance">الرصيد بعد السطر.</param>
/// <param name="Bill">تفاصيل الفاتورة، أو null لغيرها.</param>
public sealed record CustomerStatementRow(
    DateTime Date, EntryOrigin Origin, Guid EntryId, int EntryNumber, bool IsPosted, string Notes, decimal Debit, decimal Credit, decimal Balance,
    Guid ContraAccountId, string ContraAccountName, Guid CostCenterId, string CostCenterName, string Class, Guid BranchId, string BranchName, SalesBillRow? Bill);

/// <summary>ورقة لم تنته. حالتها هي الحالية، لا حالتها في آخر المدة.</summary>
/// <param name="Remaining">ما لم يُقبض أو يُدفع منها.</param>
/// <param name="IsInBalance">هل سُجّل أثرها على حساب الزبون عند إصدارها؟</param>
public sealed record PendingChequeRow(
    Guid ChequeId, int Number, string ChequeNumber, Guid ChequeTypeId, string ChequeTypeName, ChequeDirection Direction, ChequeState State, DateTime Date, DateTime DueDate,
    decimal Value, decimal Remaining, bool IsInBalance, string Notes);

/// <param name="Start">بداية الكشف، أو null من أول الملف.</param>
/// <param name="ExpectedBalance">الرصيد لو انتهت كل الأوراق: يشمل التي لم يُسجّل أثرها بعد.</param>
/// <param name="BalanceWithoutCheques">الرصيد دون الأوراق التي لم تنته، كأنها لم تُستلم.</param>
/// <param name="UnrecordedBills">فواتير الزبون الآجلة التي لا قيد لها، فليست في الرصيد.</param>
/// <param name="Ages">null إذا لم تُطلب. الديون التي لنا ثم التي علينا.</param>
public sealed record CustomerStatement(
    ReportCustomer Customer, DateTime? Start, decimal PreviousBalance, decimal Debit, decimal Credit, IReadOnlyList<CustomerStatementRow> Rows,
    IReadOnlyList<PendingChequeRow> PendingCheques, decimal ExpectedBalance, decimal BalanceWithoutCheques, IReadOnlyList<SalesBillRow> UnrecordedBills,
    IReadOnlyList<CustomerDebtAges>? Ages)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <param name="Periods">الأحدث أولاً، والأخيرة تشمل كل ما هو أقدم.</param>
public sealed record CustomerDebtAges(bool IsReceivable, decimal Balance, IReadOnlyList<decimal> Periods);
