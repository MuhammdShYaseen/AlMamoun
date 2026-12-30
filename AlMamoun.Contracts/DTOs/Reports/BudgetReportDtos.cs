namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>الموازنات مقابل الحركة. كل موازنة تشمل ما تحت حسابها ومركزها، كما في فحص التجاوز.</summary>
public sealed record BudgetReportFilter
{
    /// <summary>الفترات التي تقع كلها في المدة. والموازنة التي بلا فترة تُقارن بحركة المدة.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>هذه الفترة وما تحتها. تحل محل From و To.</summary>
    public Guid? PeriodId { get; init; }
    public Guid? AccountId { get; init; }
    /// <summary>المركز وما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public bool IncludeUnposted { get; init; }
    public BudgetRows Rows { get; init; }
    /// <summary>الموازنات التي تحرك عليها شيء.</summary>
    public bool UsedOnly { get; init; }
    public bool ExceededOnly { get; init; }
    /// <summary>عملة التقرير. الموازنات تُحوّل بسعر آخر المدة، والحركات بسعر تاريخها.</summary>
    public Guid? CurrencyId { get; init; }
}

/// <summary>المبالغ الصافية موجبة للمدين وسالبة للدائن.</summary>
/// <param name="BudgetId">Guid.Empty لحركة لا موازنة تشملها.</param>
/// <param name="CostCenterId">Guid.Empty لما لا مركز له.</param>
/// <param name="PeriodId">Guid.Empty لكل المدة.</param>
/// <param name="BranchId">Guid.Empty لكل الفروع.</param>
/// <param name="IsIncluded">تشملها موازنة أخرى في التقرير، فلا تدخل في المجاميع.</param>
public sealed record BudgetReportRow(
    Guid BudgetId, Guid AccountId, string AccountCode, string AccountName, Guid CostCenterId, string CostCenterCode, string CostCenterName, Guid PeriodId, string PeriodName,
    DateTime? Start, DateTime? End, Guid BranchId, string BranchName, decimal BudgetDebit, decimal BudgetCredit, decimal ActualDebit, decimal ActualCredit, bool IsIncluded)
{
    public decimal Budget => BudgetDebit - BudgetCredit;
    public decimal Actual => ActualDebit - ActualCredit;
    public decimal Remaining => Budget - Actual;
    /// <summary>المنفّذ من الموازنة، من مئة. null لما لا موازنة له.</summary>
    public decimal? Percent => Budget == 0 ? null : Actual / Budget * 100;
    public decimal ExceededBy => Budget == 0 ? 0 : Math.Max(0, Budget > 0 ? Actual - Budget : Budget - Actual);
}

public sealed record BudgetReport(IReadOnlyList<BudgetReportRow> Rows, decimal Budget, decimal Actual)
{
    public decimal Remaining => Budget - Actual;
}

/// <summary>أرصدة الحسابات مقابل السقوف في بطاقاتها.</summary>
public sealed record AccountLimitsFilter
{
    /// <summary>بداية الحركة. الرصيد من أول الملف دائماً.</summary>
    public DateTime? From { get; init; }
    /// <summary>إذا لم يُرسل فاليوم.</summary>
    public DateTime? To { get; init; }
    /// <summary>أعمدة الفترات. يلزمها From.</summary>
    public ReportPeriod? Period { get; init; }
    public Guid? AccountId { get; init; }
    /// <summary>سقف المدين أو سقف الدائن. إذا لم تُرسل فكلاهما.</summary>
    public BalanceLimitSide? Side { get; init; }
    public bool IncludeUnposted { get; init; }
    public bool ExceededOnly { get; init; }
    public Guid? CurrencyId { get; init; }
}

/// <summary>الأرصدة هنا موجبة في جهة السقف.</summary>
/// <param name="Balance">رصيد آخر الفترة.</param>
public sealed record AccountLimitCell(decimal Movement, decimal Balance, decimal Percent, decimal Remaining);

/// <param name="Movement">حركة المدة.</param>
/// <param name="Percent">الرصيد من السقف، من مئة. صفر إذا كان السقف صفراً.</param>
public sealed record AccountLimitRow(
    Guid AccountId, string Code, string Name, BalanceLimitSide Side, decimal Limit, decimal PreviousBalance, decimal Movement, decimal Percent, IReadOnlyList<AccountLimitCell> Cells)
{
    public decimal Balance => PreviousBalance + Movement;
    /// <summary>السالب تجاوز.</summary>
    public decimal Remaining => Limit - Balance;
}

public sealed record AccountLimitsReport(IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<AccountLimitRow> Rows);
