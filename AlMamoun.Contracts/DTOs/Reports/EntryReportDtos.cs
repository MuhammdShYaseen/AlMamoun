namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>أرصدة القيود وحركتها حسب أي أبعاد: مراكز الكلفة، والحسابات، والفروع، والعملات.</summary>
public sealed record EntryBalancesFilter : EntryReportFilter
{
    /// <summary>الحساب وما تحته، أو ما يجمعه إذا كان تجميعياً.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>الأسطر المسجّلة بهذه العملة. أما عملة التقرير فهي CurrencyId.</summary>
    public Guid? LineCurrencyId { get; init; }
    /// <summary>مركز الكلفة وحده إذا لم يُرسل.</summary>
    public IReadOnlyList<EntryDimension>? By { get; init; }
    /// <summary>أسطر الآباء في الحسابات ومراكز الكلفة والفروع.</summary>
    public bool RollUp { get; init; }
    /// <summary>مع RollUp: عدد المستويات الظاهرة. 0 لكلها.</summary>
    public int MaxLevel { get; init; }

    /// <summary>أعمدة الفترات. يلزمها From و To.</summary>
    public ReportPeriod? Period { get; init; }
    /// <summary>بداية كل فترة، إذا لم تكن الفترات متساوية. تحل محل Period و From.</summary>
    public IReadOnlyList<DateTime>? PeriodStarts { get; init; }

    /// <summary>البطاقات التي لا رصيد لها ولا حركة. مع بُعد واحد من الحسابات أو المراكز أو الفروع.</summary>
    public bool ShowEmpty { get; init; }
    /// <summary>ما تحرك ورصيده صفر.</summary>
    public bool ShowBalanced { get; init; } = true;
    /// <summary>يخفي الأسطر التي بلا مركز كلفة أو بلا فرع، إذا كان من الأبعاد.</summary>
    public bool HideUnassigned { get; init; }
}

/// <param name="Id">Guid.Empty للفئة، ولما بلا قيمة في هذا البعد.</param>
/// <param name="ParentId">أبوه داخل التقرير، أو Guid.Empty.</param>
public sealed record EntryKey(EntryDimension Dimension, Guid Id, string Code, string Name, Guid ParentId, int Level);

/// <summary>المبالغ بعملة الأسطر نفسها.</summary>
public sealed record OwnAmounts(decimal PreviousBalance, decimal Debit, decimal Credit)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <param name="Cells">حركة كل فترة، بترتيب الفترات. الرصيد المتراكم مجموعها مع PreviousBalance.</param>
/// <param name="Own">null إذا لم تكن العملة من الأبعاد ولا من الشروط.</param>
public sealed record EntryBalanceRow(
    IReadOnlyList<EntryKey> Keys, decimal PreviousDebit, decimal PreviousCredit, decimal Debit, decimal Credit, IReadOnlyList<MovementCell> Cells, OwnAmounts? Own)
{
    public decimal PreviousBalance => PreviousDebit - PreviousCredit;
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <summary>المجاميع لكل الأسطر المختارة، دون تكرار الآباء.</summary>
public sealed record EntryBalancesReport(
    IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<EntryBalanceRow> Rows, decimal PreviousDebit, decimal PreviousCredit, decimal Debit, decimal Credit);

/// <summary>أسطر القيود مجموعة حسب بُعد واحد، ولكل مجموعة رصيدها المتراكم: دفتر مركز كلفة، ودفتر عملة.</summary>
public sealed record EntryLedgerFilter : EntryReportFilter
{
    public Guid? AccountId { get; init; }
    public Guid? LineCurrencyId { get; init; }
    public EntryDimension By { get; init; } = EntryDimension.CostCenter;
}

/// <param name="Balance">رصيد المجموعة بعد السطر.</param>
/// <param name="OwnBalance">بعملة الأسطر، أو null إذا لم تكن للمجموعة عملة واحدة.</param>
public sealed record EntryLedgerRow(ReportLine Line, decimal Balance, decimal? OwnBalance);

public sealed record EntryLedgerGroup(EntryKey Key, decimal PreviousBalance, decimal Debit, decimal Credit, OwnAmounts? Own, IReadOnlyList<EntryLedgerRow> Rows)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}
