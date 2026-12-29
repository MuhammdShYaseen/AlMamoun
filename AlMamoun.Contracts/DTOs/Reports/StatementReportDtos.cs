namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>
/// شروط القوائم المالية. المدة على تاريخ السطر، وإذا لم تُرسل To فاليوم. كل المبالغ تُقسم على سعر واحد، فتبقى القوائم متوازنة بأي عملة.
/// </summary>
public record StatementFilter : EntryReportFilter
{
    /// <summary>سعر CurrencyId. إذا لم يُرسل فسعرها في آخر المدة.</summary>
    public decimal? Rate { get; init; }
    public StatementDetail Detail { get; init; }
    /// <summary>
    /// للجرد الدوري: قيمة البضاعة الموجودة في آخر المدة تنقص كلفة المبيعات وتزيد الموجودات المتداولة. لا يلزم لملف جرده مستمر.
    /// </summary>
    public bool WithGoods { get; init; }
    public InventoryPriceMethod GoodsPrice { get; init; } = InventoryPriceMethod.Average;
    /// <summary>بضاعة هذا المستودع وما تحته.</summary>
    public Guid? StoreId { get; init; }
}

/// <param name="Id">البند أو الحساب. Guid.Empty للحسابات التي بلا بند، ولقيمة البضاعة.</param>
public sealed record StatementDetailRow(Guid Id, string Code, string Name, decimal Amount);

/// <param name="Line">رقم السطر الذي تُصنّف فيه الحسابات، أو null لصف محسوب.</param>
/// <param name="Percent">نسبته إلى إيرادات المبيعات في قائمة الدخل، وإلى إجمالي الموجودات في المركز المالي. null في غيرهما.</param>
/// <param name="AccountId">للحساب التصحيحي في التدفقات النقدية.</param>
public sealed record StatementRowResponse(
    StatementRowKind Kind, int? Line, string Name, decimal Amount, decimal? Percent, Guid? AccountId, IReadOnlyList<StatementDetailRow> Details);

/// <summary>حساب تحرك ولم يظهر في القائمة.</summary>
public sealed record MissingStatementAccount(Guid AccountId, string Code, string Name, decimal Balance, UnclassifiedReason Reason);

/// <param name="Difference">
/// صفر إذا كانت القائمة متوازنة: الموجودات ناقص المطاليب وحقوق الملكية، أو تغيّر النقد الفعلي ناقص الصافي في النقد. سببه الحسابات في Missing.
/// </param>
/// <param name="Missing">رتّب تصنيفها من api/financial-statements، ثم أعد التقرير.</param>
public sealed record StatementReport(
    DateTime? From, DateTime To, Guid CurrencyId, decimal CurrencyRate, IReadOnlyList<StatementRowResponse> Rows, decimal Difference,
    IReadOnlyList<MissingStatementAccount> Missing, IReadOnlyList<DomainWarning> Warnings);

/// <summary>رصيد بند من بنود القوائم المالية.</summary>
public sealed record SectionBalanceRow(Guid SectionId, int Number, int Group, string Name, bool IsCash, decimal Debit, decimal Credit)
{
    public decimal Balance => Debit - Credit;
}

/// <summary>نتيجة حساب ختامي: المتاجرة، أو الأرباح والخسائر، أو الميزانية. لا يحتاج إلى تصنيف الحسابات.</summary>
public sealed record FinalAccountFilter : EntryReportFilter
{
    /// <summary>سعر واحد لكل المبالغ. إذا لم يُرسل فكل حركة بسعر عملة التقرير في تاريخها.</summary>
    public decimal? Rate { get; init; }
    /// <summary>حسابات الختامية التي تحته أيضاً. وإلا فنتيجة كل منها في Finals وحدها.</summary>
    public bool WithSubAccounts { get; init; }
    /// <summary>عدد مستويات الحسابات. 0 لكلها.</summary>
    public int MaxLevel { get; init; }
    /// <summary>دون بضاعة أول المدة وآخرها، كملف جرده مستمر.</summary>
    public bool WithoutGoods { get; init; }
    public InventoryPriceMethod GoodsPrice { get; init; } = InventoryPriceMethod.Average;
    public Guid? StoreId { get; init; }
    /// <summary>حساب المبيعات، لحساب نسبة الربح إليه. يشمل ما تحته.</summary>
    public Guid? SalesAccountId { get; init; }
}

/// <summary>حساب يصب في الحساب الختامي. أرقام الأب تشمل ما تحته.</summary>
/// <param name="FinalAccountId">الختامي الذي يصب فيه مباشرة.</param>
/// <param name="Goods">ما دخل فيه من قيمة البضاعة، وهو داخل في المدين أو الدائن: موجب للمدين.</param>
public sealed record FinalAccountRow(
    Guid AccountId, string Code, string Name, Guid ParentId, Guid FinalAccountId, int Level, bool IsLeaf, decimal Debit, decimal Credit, decimal Goods)
{
    public decimal Balance => Debit - Credit;
}

/// <param name="Own">نتيجة ما يصب فيه مباشرة: موجب للربح (الدائن أكبر).</param>
/// <param name="Total">ومعها ما تحته من الختامية.</param>
public sealed record FinalResultRow(Guid AccountId, string Code, string Name, Guid ParentId, int Level, decimal Own, decimal Total);

/// <param name="Debit">مجموع الأرصدة المدينة للحسابات الفرعية، ومنها ما في الختامية التي تحته.</param>
/// <param name="ProfitRatio">النتيجة إلى رصيد SalesAccountId، أو null إذا لم يُطلب أو كان رصيده صفراً.</param>
public sealed record FinalAccountReport(
    Guid AccountId, string Code, string Name, IReadOnlyList<FinalResultRow> Finals, IReadOnlyList<FinalAccountRow> Rows, decimal Debit, decimal Credit,
    decimal? ProfitRatio, IReadOnlyList<DomainWarning> Warnings)
{
    /// <summary>موجب للربح وسالب للخسارة. وللميزانية صفر.</summary>
    public decimal Result => Credit - Debit;
}
