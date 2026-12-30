namespace AlMamoun.Contracts.DTOs.Reports;

// ── الفواتير ─────────────────────────────────────────────────────────────────

/// <summary>فواتير المدة. شرط يخص الأقلام (مادة أو مستودع أو مركز كلفة أو فئة أو بيان) يجعل مبالغ كل فاتورة مبالغ أقلامها المطابقة وحدها.</summary>
public sealed record SalesBillsFilter : StockReportFilter
{
    /// <summary>true للأسطر التي عليها علامة مراجعة، و false للتي ليست عليها.</summary>
    public bool? IsChecked { get; init; }
    /// <summary>علامات كل المستخدمين، لا علامات المستخدم الحالي وحده.</summary>
    public bool AllUsersChecks { get; init; }
    public int? NumberFrom { get; init; }
    public int? NumberTo { get; init; }
    /// <summary>الصافي مع الضريبة بعملة التقرير.</summary>
    public decimal? NetFrom { get; init; }
    public decimal? NetTo { get; init; }
    /// <summary>التي لها قيد أو التي ليس لها قيد. إذا لم يُرسل فكلها.</summary>
    public bool? HasEntry { get; init; }
    /// <summary>نوع الورقة المالية التي دُفعت بها.</summary>
    public Guid? ChequeTypeId { get; init; }
    public SalesBillOrder Order { get; init; }
    /// <summary>مع كل فاتورة أقلامها.</summary>
    public bool WithItems { get; init; }
}

/// <summary>فاتورة في تقرير. المبالغ موجبة، وIsInput يبيّن اتجاهها.</summary>
public sealed record SalesBillRow
{
    /// <summary>null إذا لم تُراجَع.</summary>
    public CheckMark? Check { get; init; }
    public required Guid BillId { get; init; }
    public required int Number { get; init; }
    public required DateTime Date { get; init; }
    public required Guid BillTypeId { get; init; }
    public required string BillTypeName { get; init; }
    public required BillKind Kind { get; init; }
    public required bool IsInput { get; init; }
    public required bool IsPosted { get; init; }
    public required bool HasEntry { get; init; }
    public required Guid CustomerId { get; init; }
    public required string CustomerName { get; init; }
    public required Guid AccountId { get; init; }
    public required PaymentMethod PaymentMethod { get; init; }
    public required Guid ChequeTypeId { get; init; }
    public required Guid StoreId { get; init; }
    public required string StoreName { get; init; }
    public required Guid CostCenterId { get; init; }
    public required string CostCenterName { get; init; }
    public required Guid BranchId { get; init; }
    public required string BranchName { get; init; }
    public required long SalesmanNumber { get; init; }
    public required long VendorNumber { get; init; }
    public DateTime? DueDate { get; init; }
    /// <summary>مع الهدايا، بوحدة التقرير.</summary>
    public required decimal Quantity { get; init; }
    /// <summary>قبل الحسم والإضافة.</summary>
    public required decimal Value { get; init; }
    public required decimal Discount { get; init; }
    public required decimal Extra { get; init; }
    public required decimal Vat { get; init; }
    /// <summary>ضريبة المبيعات المعرّفة على النمط، وهي خارج الصافي.</summary>
    public required decimal SalesTax { get; init; }
    /// <summary>ما دُفع نقداً: صافي النقدية، والدفعة الأولى من غيرها.</summary>
    public required decimal Cash { get; init; }
    /// <summary>المبيعات التي حُسب منها الربح: مع الحسم والإضافة إذا كان نمط الفاتورة يجعلهما يؤثران في الربح.</summary>
    public required decimal Sales { get; init; }
    /// <summary>كلفة الكمية والهدايا عند الترحيل. صفر لغير المرحّلة، وللنمط الذي لا يدخل في الأرباح إذا لم يُطلب في BillTypeIds.</summary>
    public required decimal Cost { get; init; }
    public required string Notes { get; init; }
    public required string TextField1 { get; init; }
    public required string TextField2 { get; init; }
    public required string TextField3 { get; init; }
    public required string TextField4 { get; init; }
    public IReadOnlyList<MaterialMoveRow> Items { get; init; } = [];
    public decimal Net => Value - Discount + Extra + Vat;
    public decimal Credit => Net - Cash;
    public decimal Profits => Sales - Cost;
}

/// <summary>مجموع فواتير نمط.</summary>
public sealed record SalesTypeTotal(
    Guid BillTypeId, string BillTypeName, BillKind Kind, bool IsInput, int Bills, decimal Quantity, decimal Value, decimal Discount, decimal Extra, decimal Vat, decimal SalesTax,
    decimal Net, decimal Cash, decimal Credit, decimal Sales, decimal Cost)
{
    public decimal Profits => Sales - Cost;
}

public sealed record SalesBillsReport(IReadOnlyList<SalesBillRow> Bills, IReadOnlyList<SalesTypeTotal> ByType);

// ── الأرباح ──────────────────────────────────────────────────────────────────

/// <summary>الأرباح من الفواتير المرحّلة وحدها، لأن الربح يُحسب عند الترحيل. إذا لم تُرسل أنماط فالمبيعات ومرتجعها وكل نمط يؤثر في الأرباح.</summary>
public sealed record ProfitFilter : StockReportFilter
{
    /// <summary>المادة وحدها إذا لم يُرسل. أي ترتيب من الأبعاد، مثل الزبون، أو المجموعة ثم الشهر.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
    /// <summary>يضيف أسطر الآباء في المجموعات وحسابات الزبائن والمستودعات ومراكز الكلفة والفروع.</summary>
    public bool RollUp { get; init; }
    /// <summary>الأعلى ربحاً أولاً.</summary>
    public bool OrderByProfit { get; init; }
    /// <summary>أول الأسطر فقط. 0 لكلها.</summary>
    public int Top { get; init; }
}

/// <summary>مجموع الإخراج ناقص الإدخال، فالمرتجع يُطرح من المبيعات.</summary>
/// <param name="Quantity">دون الهدايا، بوحدة التقرير.</param>
/// <param name="Value">قبل الحسم والإضافة.</param>
/// <param name="Sales">المبيعات التي حُسب منها الربح: مع الحسم والإضافة إذا كان نمط الفاتورة يجعلهما يؤثران في الربح.</param>
/// <param name="Cost">كلفة الكمية والهدايا عند الترحيل.</param>
/// <param name="BonusCost">كلفة الهدايا وحدها، وهي داخلة في Cost.</param>
public sealed record ProfitTotals(
    decimal Quantity, decimal Bonus, decimal Quantity2, decimal Quantity3, decimal Value, decimal Discount, decimal Extra, decimal Vat, decimal Sales, decimal Cost, decimal BonusCost)
{
    public decimal Profits => Sales - Cost;
    /// <summary>ربح الوحدة مع الهدايا.</summary>
    public decimal UnitProfit => Quantity + Bonus == 0 ? 0 : Profits / (Quantity + Bonus);
    /// <summary>نسبة مئوية من المبيعات.</summary>
    public decimal PercentOfSales => Sales == 0 ? 0 : Profits / Sales * 100;
    /// <summary>نسبة مئوية من الكلفة.</summary>
    public decimal PercentOfCost => Cost == 0 ? 0 : Profits / Cost * 100;
}

/// <param name="ShareOfSales">نصيبه من مبيعات التقرير، نسبة مئوية.</param>
/// <param name="ShareOfProfits">ونصيبه من أرباحه.</param>
public sealed record ProfitRow(IReadOnlyList<StockKey> Keys, string Unit, ProfitTotals Totals, decimal ShareOfSales, decimal ShareOfProfits);

/// <param name="Gains">مجموع المواد الرابحة، مهما كانت أبعاد التقرير.</param>
/// <param name="Losses">مجموع المواد الخاسرة، بالسالب.</param>
public sealed record ProfitReport(IReadOnlyList<ProfitRow> Rows, ProfitTotals Total, decimal Gains, decimal Losses);

// ── نتيجة كل مادة ────────────────────────────────────────────────────────────

/// <summary>متاجرة كل مادة: قيمتها في كل نمط، وبضاعة أول المدة وآخرها. الأنماط كلها تدخل، فلا أثر لـ BillTypeIds.</summary>
public sealed record MaterialResultsFilter : StockReportFilter
{
    /// <summary>سعر بضاعة أول المدة وآخرها.</summary>
    public InventoryPriceMethod Method { get; init; }
}

public sealed record ResultType(Guid BillTypeId, string Name, BillKind Kind, bool IsInput);

/// <param name="Value">بعد الحسم والإضافة، دون الضريبة.</param>
public sealed record ResultCell(decimal Quantity, decimal Value);

/// <param name="Cells">خانة لكل نمط بترتيب Types.</param>
/// <param name="Result">الإخراج وبضاعة آخر المدة، ناقص الإدخال وبضاعة أولها. الموجب ربح.</param>
public sealed record MaterialResultRow(
    Guid MaterialId, string Code, string Name, string Unit, decimal OpeningQuantity, decimal OpeningValue, IReadOnlyList<ResultCell> Cells, decimal ClosingQuantity,
    decimal ClosingValue, decimal Result);

public sealed record MaterialResultsReport(
    IReadOnlyList<ResultType> Types, IReadOnlyList<MaterialResultRow> Rows, decimal OpeningValue, decimal ClosingValue, decimal Result);

// ── مبيعات مستودع ────────────────────────────────────────────────────────────

/// <summary>ما باعه مستودع (StoreId) في المدة، وما في المستودع الذي يغذّيه في آخرها.</summary>
public sealed record StoreSalesFilter : StockReportFilter
{
    /// <summary>المستودع الذي يغذّيه، وما تحته.</summary>
    public Guid? SupplyStoreId { get; init; }
    /// <summary>ما في مستودع التغذية ولم يُبع أيضاً.</summary>
    public bool IncludeUnsold { get; init; }
    /// <summary>ما بيع وليس في مستودع التغذية أيضاً.</summary>
    public bool IncludeUnavailable { get; init; }
}

/// <param name="Sold">مع الهدايا، ناقص المرتجع.</param>
/// <param name="Stock">الباقي في مستودع البيع في آخر المدة.</param>
public sealed record StoreSalesRow(Guid MaterialId, string Code, string Name, string Unit, decimal Sold, decimal Stock, decimal SupplyStock);

// ── كلفة المبيعات مع المصاريف ────────────────────────────────────────────────

/// <summary>توزيع مصاريف البيع على المواد المباعة.</summary>
public sealed record SalesCostFilter : StockReportFilter
{
    /// <summary>حساب مصاريف البيع وما تحته. رصيد حركته في المدة هو ما يُوزَّع.</summary>
    public Guid? ExpenseAccountId { get; init; }
    /// <summary>ما تُوزَّع حسبه المصاريف: الكمية، أو قيمة المبيعات، أو رقم في حقل من بطاقة المادة مضروباً بالكمية.</summary>
    public CostApportionment Basis { get; init; } = CostApportionment.Quantity;
    /// <summary>أو سعر البطاقة مضروباً بالكمية، بدل Basis.</summary>
    public MaterialPriceType? PriceBasis { get; init; }
}

/// <param name="Weight">ما وُزّعت المصاريف حسبه.</param>
/// <param name="Cost">كلفة المواد عند الترحيل.</param>
/// <param name="Expenses">حصتها من المصاريف.</param>
public sealed record SalesCostRow(
    Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Sales, decimal Cost, decimal Weight, decimal Expenses)
{
    public decimal TotalCost => Cost + Expenses;
    public decimal UnitCost => Quantity == 0 ? 0 : TotalCost / Quantity;
    public decimal Profits => Sales - TotalCost;
}

/// <param name="Expenses">مصاريف البيع في المدة.</param>
/// <param name="Undistributed">ما بقي منها لأن مجموع الأوزان صفر.</param>
public sealed record SalesCostReport(IReadOnlyList<SalesCostRow> Rows, decimal Expenses, decimal Undistributed, decimal Sales, decimal TotalCost)
{
    public decimal Profits => Sales - TotalCost;
}

// ── حركة المندوب ─────────────────────────────────────────────────────────────

/// <summary>حركة مندوب أو بائع: برقمه (VendorNumber أو SalesmanNumber) أو بمركز كلفته (CostCenterId).</summary>
public sealed record SalesmanFilter : StockReportFilter
{
    /// <summary>سعر الهدايا.</summary>
    public InventoryPriceMethod Method { get; init; }
}

/// <summary>المبيعات ناقص المرتجع.</summary>
/// <param name="Value">قبل الحسم والإضافة.</param>
public sealed record SalesmanMaterialRow(Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Bonus, decimal Value, decimal BonusValue);

/// <summary>حسميات الفواتير وإضافاتها على كل حساب.</summary>
public sealed record SalesmanAdjustmentRow(Guid AccountId, string Code, string Name, decimal Debit, decimal Credit);

/// <param name="AccountId">حساب الزبون. فارغ للفواتير التي بلا زبون.</param>
/// <param name="Sales">صافي فواتيره مع الضريبة، ناقص المرتجع.</param>
/// <param name="CashInBills">ما دُفع في الفواتير نفسها.</param>
/// <param name="Receipts">المقبوضات بسندات ناقص المدفوعات.</param>
public sealed record SalesmanCustomerRow(Guid AccountId, string Code, string Name, decimal Sales, decimal CashInBills, decimal Receipts)
{
    public decimal Remaining => Sales - CashInBills - Receipts;
}

/// <param name="Collected">كل ما قُبض: في الفواتير وبالسندات.</param>
public sealed record SalesmanReport(
    IReadOnlyList<SalesmanMaterialRow> Materials, IReadOnlyList<SalesmanAdjustmentRow> Adjustments, IReadOnlyList<SalesmanCustomerRow> Customers, decimal Sales, decimal Collected);
