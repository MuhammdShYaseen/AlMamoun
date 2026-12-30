namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>أرصدة الحسابات بكل خياراتها: ميزان المراجعة، والأرصدة، وورقة العمل.</summary>
public sealed record AccountBalancesFilter : EntryReportFilter
{
    /// <summary>الحساب وما تحته، أو ما يجمعه إذا كان تجميعياً. إذا لم يُرسل فكل الحسابات.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>بداية الرصيد السابق. إذا لم تُرسل فمن أول الملف. ونهايته اليوم السابق لـ From.</summary>
    public DateTime? PreviousFrom { get; init; }
    public int? NumberFrom { get; init; }
    public int? NumberTo { get; init; }

    /// <summary>الحسابات الفرعية وحدها، دون آبائها.</summary>
    public bool LeavesOnly { get; init; }
    /// <summary>عدد مستويات الشجرة. 0 لكلها.</summary>
    public int MaxLevel { get; init; }
    /// <summary>الحسابات التجميعية أيضاً، بمجموع فروعها، بعد بقية الحسابات. لا تدخل في المجاميع.</summary>
    public bool ShowComposite { get; init; }
    /// <summary>الحسابات التي لا رصيد سابق لها ولا حركة.</summary>
    public bool ShowEmpty { get; init; }
    /// <summary>الحسابات التي تحركت ورصيدها صفر.</summary>
    public bool ShowBalanced { get; init; } = true;
    /// <summary>جهة الرصيد النهائي. مع هذا الخيار تأتي الحسابات الفرعية وحدها.</summary>
    public BalanceSide Side { get; init; }
    /// <summary>الحسابات التي بلغ رصيدها سقفها. مع هذا الخيار تأتي الحسابات الفرعية وحدها.</summary>
    public bool OverLimitOnly { get; init; }

    /// <summary>عملة بطاقة الحساب.</summary>
    public Guid? AccountCurrencyId { get; init; }
    /// <summary>جزء من ملاحظات بطاقة الحساب.</summary>
    public string? AccountNotesContain { get; init; }
    public string? AccountNotesExclude { get; init; }
    public bool? UsesVat { get; init; }
    /// <summary>true لحسابات الزبائن وحدها، و false لإخفائها مع بقائها في مجموع آبائها.</summary>
    public bool? Customers { get; init; }
    /// <summary>القائمة التي يمثلها الحساب الختامي للحساب.</summary>
    public FinancialStatement? Statement { get; init; }
    /// <summary>رقم سطره في القوائم المالية. 0 لغير المصنّف.</summary>
    public int? StatementLine { get; init; }
    /// <summary>بنده في القوائم المالية. Guid.Empty لما لا بند له.</summary>
    public Guid? SectionId { get; init; }

    /// <summary>سطر لكل فئة في الحساب الفرعي.</summary>
    public bool PerClass { get; init; }
    /// <summary>الأرصدة بعملة بطاقة الحساب أيضاً.</summary>
    public bool WithOwnCurrency { get; init; }
    /// <summary>آخر مدين وآخر دائن وآخر سند دفع.</summary>
    public bool WithLastMovements { get; init; }
    /// <summary>يقسم كل المبالغ على هذا السعر، بدل سعر عملة التقرير في تاريخ كل حركة.</summary>
    public decimal? FixedRate { get; init; }
}

public sealed record LastMovement(DateTime Date, decimal Amount, string Notes = "");

/// <summary>أرصدة حساب. أرقام الأب مجموع ما تحته: رصيده المدين مجموع أرصدتهم المدينة، والدائن كذلك.</summary>
public sealed record AccountBalanceRow
{
    public required Guid AccountId { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    /// <summary>الأب داخل التقرير، أو Guid.Empty.</summary>
    public required Guid ParentId { get; init; }
    public required int Level { get; init; }
    public required AccountType Type { get; init; }
    public required bool IsLeaf { get; init; }
    public required string? Class { get; init; }

    public required decimal PreviousDebit { get; init; }
    public required decimal PreviousCredit { get; init; }
    public required decimal PreviousDebitBalance { get; init; }
    public required decimal PreviousCreditBalance { get; init; }
    public required decimal Debit { get; init; }
    public required decimal Credit { get; init; }
    public required decimal DebitBalance { get; init; }
    public required decimal CreditBalance { get; init; }
    /// <summary>الرصيد النهائي: موجب للمدين وسالب للدائن.</summary>
    public decimal Balance => PreviousDebit - PreviousCredit + Debit - Credit;

    public required Guid CurrencyId { get; init; }
    /// <summary>الرصيد النهائي بعملة الحساب. null إذا لم يُطلب، وللأب لأن عملات أبنائه قد تختلف.</summary>
    public required decimal? OwnBalance { get; init; }
    public required decimal? OwnPreviousBalance { get; init; }
    public required LastMovement? LastDebit { get; init; }
    public required LastMovement? LastCredit { get; init; }
    public required LastMovement? LastPayment { get; init; }

    public required Guid CustomerId { get; init; }
    /// <summary>السقف بعملة التقرير، أو null إذا لم يكن للحساب سقف.</summary>
    public required decimal? Limit { get; init; }
    public required bool IsOverLimit { get; init; }
    public required FinancialStatement Statement { get; init; }
    public required int StatementLine { get; init; }
    public required CashFlowActivity CashFlowActivity { get; init; }
    public required string SectionName { get; init; }
}

/// <summary>المجاميع من الحسابات الفرعية الظاهرة، دون التجميعية.</summary>
public sealed record AccountBalancesReport(
    IReadOnlyList<AccountBalanceRow> Rows, decimal PreviousDebit, decimal PreviousCredit, decimal PreviousDebitBalance, decimal PreviousCreditBalance,
    decimal Debit, decimal Credit, decimal DebitBalance, decimal CreditBalance);

/// <summary>حركة الحسابات موزعة على فترات. From و To مطلوبان.</summary>
public sealed record AccountMovementFilter : EntryReportFilter
{
    /// <summary>إذا لم يُرسل فكل الحسابات.</summary>
    public Guid? AccountId { get; init; }
    public ReportPeriod Period { get; init; } = ReportPeriod.Monthly;
    /// <summary>بداية كل فترة، إذا لم تكن الفترات متساوية. تحل محل Period و From.</summary>
    public IReadOnlyList<DateTime>? PeriodStarts { get; init; }
    /// <summary>سطر لكل حساب في الشجرة. وإلا فسطر واحد للحساب المطلوب بمجموع ما تحته.</summary>
    public bool PerAccount { get; init; }
    /// <summary>سطر لكل مركز كلفة، بدل الحسابات.</summary>
    public bool PerCostCenter { get; init; }
    public bool LeavesOnly { get; init; }
    public int MaxLevel { get; init; }
    public bool ShowEmpty { get; init; }
}

public sealed record MovementPeriod(int Number, DateTime Start, DateTime End);

public sealed record MovementCell(decimal Debit, decimal Credit)
{
    public decimal Balance => Debit - Credit;
}

/// <param name="Id">الحساب، أو مركز الكلفة. Guid.Empty لكل الحسابات معاً أو لما بلا مركز.</param>
/// <param name="Cells">بترتيب الفترات نفسه.</param>
public sealed record MovementRow(
    Guid Id, string Code, string Name, Guid ParentId, int Level, bool IsLeaf, decimal PreviousBalance, IReadOnlyList<MovementCell> Cells, decimal Debit, decimal Credit)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

public sealed record AccountMovementReport(IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<MovementRow> Rows);

/// <summary>حساب في الشجرة، بترتيب العرض: كل حساب وبعده ما تحته.</summary>
public sealed record AccountTreeRow(
    Guid Id, string Code, string Name, Guid ParentId, string ParentName, int Level, AccountType Type, int ChildrenCount, Guid FinalAccountId, string FinalAccountName,
    Guid CustomerId, string CustomerName, bool IsSync);

/// <summary>رصيد حساب فرعي بعملة واحدة من عملات أسطره.</summary>
/// <param name="Debit">بالعملة الأساسية.</param>
/// <param name="OwnBalance">بعملة الأسطر، كل سطر بسعره.</param>
public sealed record CurrencyBalanceRow(
    Guid AccountId, string Code, string Name, string ParentName, Guid CurrencyId, string CurrencyCode, string CurrencyName, decimal Debit, decimal Credit, decimal OwnBalance)
{
    public decimal Balance => Debit - Credit;
}

/// <summary>مقبوضات الصناديق ومدفوعاتها حسب الحساب المقابل. ContraAccountId في الشروط العامة يحدد الحسابات المقابلة. From و To مطلوبان.</summary>
public sealed record CashMovementFilter : EntryReportFilter
{
    /// <summary>الصندوق وما تحته.</summary>
    public required Guid AccountId { get; init; }
    /// <summary>الصناديق التي لا رصيد لها ولا حركة.</summary>
    public bool ShowEmpty { get; init; }
}

public sealed record CashContraRow(Guid AccountId, string Code, string Name, Guid ParentId, string ParentName, decimal Receipts, decimal Payments);

/// <summary>صندوق. أرقامه تشمل ما تحته، وحساباته المقابلة له وحده.</summary>
/// <param name="CurrentBalance">رصيده الفعلي من قيوده حتى نهاية المدة.</param>
public sealed record CashAccountRow(
    Guid AccountId, string Code, string Name, Guid ParentId, int Level, decimal Opening, decimal Receipts, decimal Payments, decimal CurrentBalance,
    IReadOnlyList<CashContraRow> Contras)
{
    public decimal Closing => Opening + Receipts - Payments;
    /// <summary>ما لا يفسره الحساب المقابل. سببه القيود التي في Mismatches.</summary>
    public decimal Difference => CurrentBalance - Closing;
}

/// <summary>قيد لا تساوي أسطره المقابلة ما على الصندوق فيه: حساب مقابل ناقص أو خاطئ.</summary>
public sealed record CashMismatch(Guid EntryId, int EntryNumber, DateTime Date, Guid AccountId, string AccountName, decimal Difference);

public sealed record CashMovementReport(IReadOnlyList<CashAccountRow> Accounts, IReadOnlyList<CashMismatch> Mismatches);

public sealed record FavoriteAccountsFilter
{
    /// <summary>إذا لم يُرسل فالمستخدم الحالي.</summary>
    public Guid? UserId { get; init; }
    public bool IncludeUnposted { get; init; }
    /// <summary>دون القيود التي تاريخها بعد اليوم.</summary>
    public bool UntilToday { get; init; }
    /// <summary>الحسابات التي رصيدها صفر.</summary>
    public bool ShowBalanced { get; init; }
    public bool CustomersOnly { get; init; }
    /// <summary>أكبر من هذا المبلغ، في أي جهة.</summary>
    public decimal? MoreThan { get; init; }
    public decimal? LessThan { get; init; }
}

/// <summary>حساب مفضل، أو مركز كلفة مفضل على كل الحسابات.</summary>
/// <param name="Balance">بعملة الحساب، وللتجميعي وللمركز وحده بالعملة الأساسية.</param>
public sealed record FavoriteAccountRow(
    Guid AccountId, string Code, string Name, Guid CostCenterId, string CostCenterCode, string CostCenterName, Guid CurrencyId, string CurrencyCode, decimal Balance);
