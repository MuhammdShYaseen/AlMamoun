namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>المواد المطلوبة حسب أي أبعاد. الأبعاد نفسها في تقارير المواد، وBill هو الطلبية.</summary>
public sealed record OrderDemandFilter : OrderReportFilter
{
    /// <summary>المادة وحدها إذا لم يُرسل.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
    /// <summary>أسطر الآباء في المجموعات والمستودعات ومراكز الكلفة وحسابات الزبائن.</summary>
    public bool RollUp { get; init; }
}

/// <param name="Percent">المنجز من المطلوب بعد ما قُسّم، من مئة.</param>
/// <param name="States">ما في كل حالة الآن.</param>
public sealed record OrderDemandRow(
    IReadOnlyList<StockKey> Keys, string Unit, int Orders, decimal Quantity, decimal Bonus, decimal Fulfilled, decimal Divided, decimal Remaining, decimal Percent, decimal Net,
    decimal RemainingNet, IReadOnlyList<OrderStateAmount> States);

public sealed record OrderDemandReport(IReadOnlyList<OrderReportState> States, IReadOnlyList<OrderDemandRow> Rows);

/// <summary>أثر الطلبيات المفتوحة على المخزون. الموجود من أرصدة المستودعات الآن.</summary>
public sealed record OrderStockFilter : OrderReportFilter
{
    /// <summary>كل مستودع وحده.</summary>
    public bool PerStore { get; init; }
    /// <summary>مقارنة الموجود بعد الطلبيات بحد البطاقة أو بقيمة.</summary>
    public StockLimitCheck Check { get; init; }
    public decimal MinQuantity { get; init; }
    public decimal MaxQuantity { get; init; }
    /// <summary>المواد التي لا طلبيات عليها أيضاً.</summary>
    public bool IncludeUnordered { get; init; }
    /// <summary>التي لا يكفي موجودها مع المشتريات لطلبيات البيع.</summary>
    public bool ShortOnly { get; init; }
}

/// <param name="Ordered">دون ما انتقل إلى طلبيات مقسّمة.</param>
public sealed record OrderedAmount(decimal Ordered, decimal Fulfilled, decimal Remaining);

/// <param name="StockAfter">الموجود مع الباقي من المشتريات ناقص الباقي من المبيعات.</param>
/// <param name="Shortage">ما ينقص لتغطية طلبيات البيع، أو صفر.</param>
/// <param name="Difference">الموجود بعد الطلبيات ناقص الحد في Check: السالب نقص. صفر دون مقارنة.</param>
public sealed record OrderStockRow(
    Guid MaterialId, string Code, string Name, Guid GroupId, string Unit, Guid? StoreId, string? StoreName, OrderedAmount Purchases, OrderedAmount Sales, decimal Stock,
    decimal StockAfter, decimal Shortage, decimal LowLimit, decimal HighLimit, decimal OrderLimit, decimal Difference);

/// <summary>الباقي من الطلبيات المفتوحة حسب موعد تسليمها المتفق عليه. طلبيات الشراء إذا لم تُرسل Direction.</summary>
public sealed record OrderArrivalsFilter : OrderReportFilter
{
    /// <summary>أول موعد. ما قبله يأتي في Late.</summary>
    public DateTime? DueFrom { get; init; }
    public DateTime? DueTo { get; init; }
    public ReportPeriod Period { get; init; } = ReportPeriod.Weekly;
}

/// <param name="Cells">الباقي في كل فترة.</param>
/// <param name="Late">الباقي مما فات موعده قبل أول فترة.</param>
/// <param name="Later">الباقي مما موعده بعد آخر فترة.</param>
public sealed record OrderArrivalRow(
    Guid MaterialId, string Code, string Name, string Unit, decimal Ordered, decimal Fulfilled, decimal Remaining, decimal Late, IReadOnlyList<decimal> Cells, decimal Later);

public sealed record OrderArrivalsReport(IReadOnlyList<MovementPeriod> Periods, IReadOnlyList<OrderArrivalRow> Rows);

/// <summary>أقلام خطط الشراء.</summary>
public sealed record PlannedPurchasesFilter
{
    /// <summary>تاريخ الخطة.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public Guid? PlanId { get; init; }
    public Guid? SupplierId { get; init; }
    public Guid? SalesOrderId { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    /// <summary>true للتي وُلّدت طلبيتها.</summary>
    public bool? IsOrdered { get; init; }
    public ReportUnit Unit { get; init; } = ReportUnit.Default;
    /// <summary>سطر لكل مادة ومورد، دون طلبيات البيع.</summary>
    public bool Merge { get; init; }
}

/// <param name="SalesQuantity">كمية القلم في طلبية البيع.</param>
/// <param name="Quantity">ما سيُشترى له.</param>
/// <param name="PlanId">Guid.Empty مع Merge، وكذلك ما يخص الخطة والطلبيات.</param>
public sealed record PlannedPurchaseRow(
    Guid PlanId, int PlanNumber, string PlanCode, DateTime? PlanDate, Guid SupplierId, string SupplierName, Guid MaterialId, string Code, string Name, string Unit,
    decimal Quantity, decimal SalesQuantity, Guid SalesOrderId, int? SalesOrderNumber, string CustomerName, DateTime? PreparationDate, Guid PurchaseOrderId, int? PurchaseOrderNumber,
    DateTime? PurchaseOrderDate);
