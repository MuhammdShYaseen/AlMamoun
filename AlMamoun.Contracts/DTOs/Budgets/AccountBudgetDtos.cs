using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Budgets;

/// <summary>موازنة حساب. في التعديل: ما لا يُرسل يبقى كما هو.</summary>
public sealed record AccountBudgetRequest
{
    /// <summary>للإضافة فقط. لكل حساب موازنة واحدة، وتشمل ما تحته من حسابات.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<AccountBudgetLineRequest>? Lines { get; init; }
    public int? Security { get; init; }
}

/// <summary>قيمة بالعملة الأساسية، في المدين أو الدائن.</summary>
public sealed record AccountBudgetLineRequest
{
    /// <summary>يشمل ما تحته من مراكز. وتركه يعني الحركات التي لا مركز كلفة لها.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>تركه يعني كل المدة.</summary>
    public Guid? PeriodId { get; init; }
    /// <summary>تركه يعني كل الفروع.</summary>
    public Guid? BranchId { get; init; }
    public decimal Debit { get; init; }
    public decimal Credit { get; init; }
}

public sealed record AccountBudgetSummary(
    Guid Id, int Number, Guid AccountId, string AccountCode, string AccountName, decimal Debit, decimal Credit, int LineCount);

public sealed record AccountBudgetLineResponse(
    Guid Id, Guid CostCenterId, string CostCenterName, Guid PeriodId, string PeriodName, Guid BranchId, string BranchName, decimal Debit, decimal Credit);

public sealed record AccountBudgetDetails(
    Guid Id, int Number, Guid AccountId, string AccountCode, string AccountName, int Security, IReadOnlyList<AccountBudgetLineResponse> Lines);

// ── فحص التجاوز ─────────────────────────────────────────────────────────────

/// <summary>حركة لم تُسجّل بعد، ويُسأل هل تتجاوز الموازنة.</summary>
public sealed record BudgetCheckRequest
{
    [Required]
    public Guid AccountId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>اليوم إذا لم يُرسل.</summary>
    public DateTime? Date { get; init; }
    /// <summary>بالعملة الأساسية.</summary>
    public decimal Debit { get; init; }
    public decimal Credit { get; init; }
    /// <summary>يحسب القيود غير المرحّلة أيضاً، والفواتير الآجلة التي لم يولَّد قيدها.</summary>
    public bool IncludePending { get; init; }
}

/// <summary>حال موازنة تتأثر بالحركة. المبالغ موجبة للمدين وسالبة للدائن.</summary>
/// <param name="Actual">ما سُجّل قبل الحركة.</param>
/// <param name="Change">أثر الحركة.</param>
/// <param name="ExceededBy">كم يتجاوز المجموع الموازنة، أو صفر.</param>
public sealed record BudgetStatusResponse(
    Guid BudgetId, Guid AccountId, string AccountCode, string AccountName, AccountBudgetLineResponse Line,
    decimal Budget, decimal Actual, decimal Change, decimal ExceededBy)
{
    public decimal Total => Actual + Change;
    public bool IsExceeded => ExceededBy > 0;
}

/// <param name="LimitWarning">تجاوز سقف الرصيد في بطاقة الحساب، أو null.</param>
public sealed record BudgetCheckResponse(IReadOnlyList<BudgetStatusResponse> Budgets, DomainWarning? LimitWarning)
{
    public bool IsExceeded => LimitWarning is not null || Budgets.Any(b => b.IsExceeded);
}

// ── الاستيراد ───────────────────────────────────────────────────────────────

/// <summary>استيراد الموازنات بالرموز، من ملف جدول مثلاً.</summary>
public sealed record BudgetImportRequest
{
    [Required]
    public required IReadOnlyList<BudgetImportRow> Rows { get; init; }
    /// <summary>يستبدل القيمة إذا كانت للحساب موازنة بالمركز والفترة والفرع نفسها. وإلا تبقى الموجودة.</summary>
    public bool UpdateExisting { get; init; }
}

public sealed record BudgetImportRow
{
    [Required]
    public required string AccountCode { get; init; }
    public string? CostCenterCode { get; init; }
    public string? PeriodCode { get; init; }
    public string? BranchCode { get; init; }
    public decimal Debit { get; init; }
    public decimal Credit { get; init; }
}

/// <param name="Row">ترتيب السطر في الطلب، من 1.</param>
public sealed record BudgetImportResult(int Row, BudgetImportStatus Status);

/// <summary>مركز كلفة في ترتيبه المحفوظ لعرض الموازنات.</summary>
public sealed record BudgetCostCenter(Guid Id, string Code, string Name);
