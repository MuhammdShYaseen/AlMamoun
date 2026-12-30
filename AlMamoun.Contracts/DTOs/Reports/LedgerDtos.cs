namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>دفتر الأستاذ.</summary>
public record LedgerFilter : EntryReportFilter
{
    /// <summary>true للأسطر التي عليها علامة مراجعة، و false للتي ليست عليها. الأرصدة والمجاميع تبقى من كل الأسطر، والسطر المجموع لا علامة له.</summary>
    public bool? IsChecked { get; init; }
    /// <summary>علامات كل المستخدمين، لا علامات المستخدم الحالي وحده.</summary>
    public bool AllUsersChecks { get; init; }
    /// <summary>الحسابات التي فوق هذا المستوى فقط. 1 للحساب المطلوب وحده، و 0 لكل ما تحته.</summary>
    public int MaxLevel { get; init; }
    /// <summary>يبدأ كل حساب من اليوم التالي لآخر مطابقة له قبل نهاية المدة. الحساب الذي لم يُطابَق يبدأ من From.</summary>
    public bool FromLastReconciliation { get; init; }
    /// <summary>الرصيد السابق من القيود التي تحقق شرط البيان وحدها.</summary>
    public bool PreviousMatchesNotes { get; init; }
    /// <summary>أسطر الحساب في القيد الواحد تُجمع في سطر.</summary>
    public bool MergeEntryLines { get; init; }
    /// <summary>أسطر الورقة المالية الواحدة في اليوم الواحد تُجمع في سطر.</summary>
    public bool MergeCheques { get; init; }
    /// <summary>الحسابات التي لا رصيد سابق لها ولا حركة.</summary>
    public bool ShowEmpty { get; init; }
}

/// <summary>المستند الذي ولّد القيد.</summary>
/// <param name="Name">نمط المستند، ومعه رقم الورقة إذا كان ورقة مالية. فارغ للقيد اليدوي.</param>
public sealed record EntryOrigin(JournalEntrySourceType Type, Guid Id, int Number, string Name);

/// <summary>سطر قيد في تقرير.</summary>
public sealed record ReportLine
{
    public required Guid EntryId { get; init; }
    /// <summary>فارغ للسطر المجموع من عدة أسطر.</summary>
    public required Guid LineId { get; init; }
    public required int EntryNumber { get; init; }
    public required DateTime Date { get; init; }
    public required bool IsPosted { get; init; }
    public required DateTime? PostedDate { get; init; }
    public required Guid AccountId { get; init; }
    public required string AccountCode { get; init; }
    public required string AccountName { get; init; }
    /// <summary>بعملة التقرير.</summary>
    public required decimal Debit { get; init; }
    public required decimal Credit { get; init; }
    /// <summary>بعملة السطر.</summary>
    public required decimal OwnDebit { get; init; }
    public required decimal OwnCredit { get; init; }
    public required Guid CurrencyId { get; init; }
    public required string CurrencyCode { get; init; }
    public required decimal CurrencyRate { get; init; }
    public required string Notes { get; init; }
    public required string EntryNotes { get; init; }
    public required Guid ContraAccountId { get; init; }
    public required string ContraAccountCode { get; init; }
    public required string ContraAccountName { get; init; }
    public required Guid CostCenterId { get; init; }
    public required string CostCenterName { get; init; }
    public required string Class { get; init; }
    public required Guid BranchId { get; init; }
    public required string BranchName { get; init; }
    public required EntryOrigin Origin { get; init; }
    /// <summary>مادة القلم الذي ولّد السطر، في قيود الفواتير المفصّلة.</summary>
    public required LineMaterial? Material { get; init; }
}

/// <param name="Quantity">بوحدة القلم. ولحساب الهدايا كمية الهدية.</param>
public sealed record LineMaterial(Guid Id, string Name, decimal Quantity, string Unit);

/// <param name="Balance">رصيد الحساب بعد السطر.</param>
public sealed record LedgerRow(ReportLine Line, decimal Balance)
{
    /// <summary>null إذا لم يُراجَع.</summary>
    public CheckMark? Check { get; init; }
}

/// <summary>حساب في الدفتر. أرقامه تشمل ما تحته، وأسطره أسطره وحده.</summary>
public sealed record LedgerAccount(
    Guid AccountId, string Code, string Name, int Level, DateTime? Start, decimal PreviousBalance, decimal Debit, decimal Credit, IReadOnlyList<LedgerRow> Rows)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

public sealed record LedgerReport(IReadOnlyList<LedgerAccount> Accounts, decimal PreviousBalance, decimal Debit, decimal Credit)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <summary>اليومية. المدة هنا على تاريخ القيد لا تاريخ السطر.</summary>
public sealed record JournalFilter : EntryReportFilter
{
    /// <summary>true للأسطر التي عليها علامة مراجعة، و false للتي ليست عليها.</summary>
    public bool? IsChecked { get; init; }
    /// <summary>علامات كل المستخدمين، لا علامات المستخدم الحالي وحده.</summary>
    public bool AllUsersChecks { get; init; }
    public int? NumberFrom { get; init; }
    public int? NumberTo { get; init; }
    /// <summary>مبلغ السطر بعملة التقرير، والحدّان داخلان.</summary>
    public decimal? AmountFrom { get; init; }
    public decimal? AmountTo { get; init; }
    /// <summary>الجهة التي يُطبَّق عليها حدّا المبلغ.</summary>
    public BalanceSide AmountSide { get; init; }
    /// <summary>الترتيب حسب رقم القيد، وإلا فحسب تاريخه.</summary>
    public bool ByNumber { get; init; }
    /// <summary>قيود كل فرع معاً.</summary>
    public bool ByBranch { get; init; }
}

/// <summary>قيد في اليومية، بأسطره التي تحقق الشروط.</summary>
public sealed record JournalReportEntry(
    Guid Id, int Number, DateTime Date, bool IsPosted, DateTime? PostedDate, string Notes, Guid BranchId, string BranchName, EntryOrigin Origin,
    decimal Debit, decimal Credit, IReadOnlyList<ReportLine> Lines)
{
    /// <summary>null إذا لم يُراجَع.</summary>
    public CheckMark? Check { get; init; }
}

public sealed record JournalReport(IReadOnlyList<JournalReportEntry> Entries, decimal Debit, decimal Credit);

/// <summary>مجموع حساب في اليومية بعملة واحدة وجهة واحدة.</summary>
public sealed record JournalAccountRow(
    Guid AccountId, string Code, string Name, Guid ParentId, Guid CurrencyId, string CurrencyCode, decimal Debit, decimal Credit, decimal OwnDebit, decimal OwnCredit);

/// <summary>حركة الصندوق في يوم: كل القيود التي فيها سطر عليه، بأسطرها كلها.</summary>
public sealed record CashDay(
    Guid AccountId, string Code, string Name, DateTime Date, decimal PreviousBalance, decimal Debit, decimal Credit, IReadOnlyList<JournalReportEntry> Entries)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <summary>حدود القيود في الملف. كلها null إذا لم يكن فيه قيد.</summary>
public sealed record EntryRange(int? FirstNumber, int? LastNumber, DateTime? FirstDate, DateTime? LastDate);

/// <summary>رصيد زبون الفاتورة حتى تاريخها، والفاتورة نفسها داخلة فيه.</summary>
/// <param name="PendingCheques">أثر الأوراق التي لم تُقبض ولم تُدفع بعد، وليس داخلاً في Balance.</param>
public sealed record BillAccountBalance(Guid AccountId, Guid CurrencyId, decimal Balance, decimal PendingCheques);
