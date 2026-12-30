namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>قيمة بُعد في سطر، مثل مستودع أو لون.</summary>
/// <param name="Id">Guid.Empty لما ليس بطاقة، مثل اللون والفئة.</param>
/// <param name="Name">فارغ للأقلام التي بلا قيمة في هذا البعد.</param>
/// <param name="ParentId">أبوه: للمادة مجموعتها، وللزبون حسابه.</param>
/// <param name="Level">مستواه في شجرته من الصفر.</param>
public sealed record StockKey(StockDimension Dimension, Guid Id, string Code, string Name, Guid ParentId, int Level);

/// <summary>مجموع أقلام بوحدة التقرير وعملته.</summary>
/// <param name="Quantity">دون الهدايا.</param>
/// <param name="Quantity2">بالوحدة الثانية، دون الهدايا.</param>
/// <param name="Value">قبل الحسم والإضافة.</param>
/// <param name="Discount">حسم الأقلام وحصتها من حسم الفاتورة.</param>
/// <param name="Cost">كلفة ما خرج بالسعر الوسطي عند ترحيله.</param>
/// <param name="Moves">عدد الأقلام.</param>
/// <param name="Bills">عدد الفواتير.</param>
public sealed record StockTotals(
    decimal Quantity, decimal Bonus, decimal Quantity2, decimal Quantity3, decimal Value, decimal Discount, decimal Extra, decimal Vat, decimal Cost, int Moves, int Bills)
{
    public decimal Moved => Quantity + Bonus;
    public decimal Net => Value - Discount + Extra;
}

// ── الجرد ────────────────────────────────────────────────────────────────────

/// <summary>جرد المواد في آخر المدة. إذا أُرسلت From ظهرت معه بضاعة أولها وما دخل وما خرج.</summary>
public sealed record StockInventoryFilter : StockReportFilter
{
    /// <summary>المادة وحدها إذا لم يُرسل. أي ترتيب من الأبعاد، مثل المادة ثم المستودع، أو اللون وحده.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
    /// <summary>تُحسب الأسعار من كل حركات المادة، لا من الأقلام المختارة وحدها.</summary>
    public InventoryPriceMethod Method { get; init; }
    /// <summary>سعر المادة في كل مستودع من حركاته وحده.</summary>
    public bool CostPerStore { get; init; }
    /// <summary>المواد التي لم تتحرك أيضاً. يصلح إذا كانت الأبعاد من بطاقة المادة وحدها.</summary>
    public bool IncludeUnmoved { get; init; }
    /// <summary>إخفاء ما كميته صفر.</summary>
    public bool HideBalanced { get; init; }
    /// <summary>ما تنتهي صلاحيته من هذا التاريخ. مع ExpireTo تبقى المواد ذات الصلاحية وحدها.</summary>
    public DateTime? ExpireFrom { get; init; }
    public DateTime? ExpireTo { get; init; }
    /// <summary>مجاميع المجموعات، كل منها مع ما تحتها.</summary>
    public bool WithGroups { get; init; }
    /// <summary>توزيع كمية كل مادة على وحداتها، مثل 3 صناديق و4 قطع.</summary>
    public bool WithParts { get; init; }
}

public sealed record StockPart(string Unit, decimal Quantity);

/// <param name="Unit">فارغ إذا لم تكن المادة من أبعاد السطر.</param>
/// <param name="Price">القيمة على الكمية، أو سعر المادة إذا كانت كميتها صفراً.</param>
public sealed record StockInventoryRow(
    IReadOnlyList<StockKey> Keys, string Unit, decimal OpeningQuantity, decimal OpeningValue, StockTotals In, StockTotals Out,
    decimal Quantity, decimal Quantity2, decimal Quantity3, decimal Price, decimal Value, IReadOnlyList<StockPart> Parts);

/// <param name="Groups">أسطر المجموعات إذا طُلبت، بترتيب شجرتها.</param>
public sealed record StockInventory(
    DateTime? From, DateTime To, IReadOnlyList<StockInventoryRow> Rows, IReadOnlyList<StockInventoryRow> Groups, decimal OpeningValue, decimal Value);

// ── الحركة ───────────────────────────────────────────────────────────────────

/// <summary>مجاميع الحركة حسب أي أبعاد وأي فترات: المواد والمجموعات والمستودعات ومراكز الكلفة وأنماط الفواتير، والشهور، والأكثر حركة.</summary>
public sealed record StockMovementFilter : StockReportFilter
{
    /// <summary>المادة وحدها إذا لم يُرسل.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
    /// <summary>يضيف أسطر الآباء في المجموعات والمستودعات ومراكز الكلفة والفروع، وكل منها يشمل ما تحته.</summary>
    public bool RollUp { get; init; }
    /// <summary>خانة لكل فترة. تلزمه From.</summary>
    public ReportPeriod? Period { get; init; }
    /// <summary>بدايات فترات يحددها المستخدم، بدل Period.</summary>
    public IReadOnlyList<DateTime>? PeriodStarts { get; init; }
    /// <summary>الكمية قبل From في كل سطر، وتدخل في رصيد الفترات.</summary>
    public bool WithOpening { get; init; }
    /// <summary>إذا أُرسل حُسبت قيمة صافي الحركة بهذا السعر.</summary>
    public InventoryPriceMethod? Method { get; init; }
    public StockOrder Order { get; init; }
    /// <summary>كيف يُجمع الإدخال والإخراج في Order؟</summary>
    public StockFlow Flow { get; init; }
    /// <summary>أول الأسطر فقط. 0 لكلها.</summary>
    public int Top { get; init; }
    /// <summary>المواد التي لم تتحرك أيضاً. يصلح إذا كانت الأبعاد من بطاقة المادة وحدها.</summary>
    public bool IncludeUnmoved { get; init; }
}

/// <param name="Balance">الكمية في آخر الفترة مع الهدايا: ما قبلها، وما دخل ناقص ما خرج.</param>
public sealed record StockCell(StockTotals In, StockTotals Out, decimal Balance);

/// <param name="Opening">الكمية قبل المدة، إذا طُلبت.</param>
/// <param name="Cells">خانة لكل فترة، أو خانة واحدة للمدة كلها.</param>
/// <param name="PricedValue">قيمة صافي الحركة بسعر Method، أو null إذا لم يُطلب.</param>
/// <param name="Percent">نصيبه من مجموع الأسطر حسب Order، أو null مع Code.</param>
/// <param name="FirstPurchase">أول شراء في المدة.</param>
/// <param name="LastSale">آخر بيع فيها.</param>
/// <param name="LastMove">آخر حركة فيها من أي نوع.</param>
public sealed record StockMovementRow(
    IReadOnlyList<StockKey> Keys, string Unit, decimal Opening, IReadOnlyList<StockCell> Cells, StockTotals In, StockTotals Out, decimal Balance,
    decimal? PricedValue, decimal? Percent, DateTime? FirstPurchase, DateTime? LastSale, DateTime? LastMove);

public sealed record StockMovementReport(IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<StockMovementRow> Rows, StockTotals In, StockTotals Out);

// ── الحدود والراكد والسالب ───────────────────────────────────────────────────

/// <summary>كمية كل مادة مقابل حدودها. الكمية من أول الملف حتى To، وFrom لحركة المدة ومتوسط المبيع.</summary>
public sealed record StockLimitsFilter : StockReportFilter
{
    /// <summary>المادة وحدها إذا لم يُرسل. حدود المواد التي في سطر واحد تُجمع.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
    public StockLimitCheck Check { get; init; }
    /// <summary>القيمة الدنيا في AboveValue وBetween، بوحدة التقرير.</summary>
    public decimal MinQuantity { get; init; }
    /// <summary>القيمة العليا في BelowValue وBetween.</summary>
    public decimal MaxQuantity { get; init; }
    public bool HideBalanced { get; init; }
    public bool IncludeUnmoved { get; init; }
    /// <summary>متوسط المبيع في اليوم أو الشهر أو غيرهما. تلزمه From.</summary>
    public ReportPeriod? AveragePer { get; init; }
}

/// <param name="Difference">الكمية ناقص الحد في Check: السالب نقص والموجب زيادة. صفر إذا لم تُطلب مقارنة.</param>
/// <param name="SalesAverage">كمية المبيعات دون الهدايا والمرتجعات.</param>
public sealed record StockLimitsRow(
    IReadOnlyList<StockKey> Keys, string Unit, decimal LowLimit, decimal HighLimit, decimal OrderLimit, decimal Opening, decimal In, decimal Out,
    decimal Quantity, decimal Difference, decimal? SalesAverage);

/// <summary>المواد قليلة الحركة. شروط الزبون والنمط ومركز الكلفة تحدد ما يُعد حركة، ولا تنقص الكمية الموجودة.</summary>
public sealed record IdleMaterialsFilter : StockReportFilter
{
    /// <summary>المادة راكدة إذا كان عدد فواتيرها في المدة أقل منه.</summary>
    public int LessThanMoves { get; init; } = 3;
    /// <summary>دون المواد التي لم تتحرك أبداً في المدة.</summary>
    public bool MovedOnly { get; init; }
    /// <summary>المواد التي ليس لها كمية أيضاً.</summary>
    public bool IncludeEmpty { get; init; }
    public InventoryPriceMethod Method { get; init; }
}

/// <param name="Moves">عدد الفواتير في المدة.</param>
/// <param name="MovedQuantity">صافي ما تحرك في المدة: الموجب إدخال.</param>
/// <param name="LastMove">آخر حركة من أي نوع حتى To.</param>
/// <param name="FirstPurchase">أول شراء من أول الملف.</param>
public sealed record IdleMaterialRow(
    Guid MaterialId, string Code, string Name, Guid GroupId, string Unit, decimal Quantity, decimal Price, decimal Value, int Moves, decimal MovedQuantity,
    DateTime? LastMove, DateTime? FirstPurchase, DateTime? LastSale);

/// <param name="Moved">كمية القلم مع الهدايا.</param>
/// <param name="Balance">كمية المادة في المستودع بعد القلم.</param>
public sealed record NegativeIssueRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid StoreId, string StoreName, Guid BillId, int BillNumber, Guid BillTypeId, string BillTypeName,
    DateTime Date, Guid CostCenterId, string CostCenterName, string Notes, decimal Moved, decimal Balance);

/// <param name="Lowest">أدنى كمية وصلت إليها المادة في المستودع.</param>
public sealed record LowestStockRow(Guid MaterialId, string Code, string Name, string Unit, Guid StoreId, string StoreName, decimal Lowest);

public sealed record NegativeStockReport(IReadOnlyList<NegativeIssueRow> Rows, IReadOnlyList<LowestStockRow> Lowest);

// ── مطابقة قيمة المخزون ──────────────────────────────────────────────────────

/// <summary>قيمة المخزون في يوم بأسعار البيع المسجّلة ليومها، ومقارنتها برصيد حساب.</summary>
public sealed record StockValueFilter
{
    /// <summary>إذا لم يُرسل فاليوم.</summary>
    public DateTime? Date { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    public Guid? StoreId { get; init; }
    public MaterialPriceType PriceType { get; init; } = MaterialPriceType.EndUser;
    /// <summary>حساب البضاعة الذي يُقارن رصيده بقيمة المخزون.</summary>
    public Guid? AccountId { get; init; }
}

public sealed record StockValueRow(Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Price)
{
    public decimal Value => Quantity * Price;
}

/// <param name="PriceDate">يوم السجل الذي أُخذت منه الأسعار، أو null إذا أُخذت من البطاقات لعدم وجود سجل قبله.</param>
/// <param name="Difference">قيمة المخزون ناقص رصيد الحساب.</param>
public sealed record StockValueReport(DateTime Date, DateTime? PriceDate, IReadOnlyList<StockValueRow> Rows, decimal Value, decimal? AccountBalance, decimal? Difference);
