namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>اختيار الطلبيات وأقلامها. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public record OrderReportFilter
{
    /// <summary>تاريخ الطلبية.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public OrderDirection? Direction { get; init; }
    public IReadOnlyList<Guid>? OrderTypeIds { get; init; }
    public int? Number { get; init; }
    /// <summary>إذا لم تُرسل فالمفتوحة وحدها.</summary>
    public IReadOnlyList<OrderStatus>? Statuses { get; init; }
    public Guid? CustomerId { get; init; }
    /// <summary>زبائن هذا الحساب وما تحته.</summary>
    public Guid? AccountId { get; init; }
    public Guid? CustomerConditionId { get; init; }
    /// <summary>شرط طلبيات محفوظ.</summary>
    public Guid? OrderConditionId { get; init; }
    public PaymentMethod? PaymentMethod { get; init; }
    /// <summary>الطلبيات المسجّلة باسم هذا المستخدم.</summary>
    public Guid? RecordedById { get; init; }
    public Guid? BranchId { get; init; }

    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    /// <summary>شرط مواد محفوظ.</summary>
    public Guid? ConditionId { get; init; }
    /// <summary>مستودع القلم وما تحته.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>مركز القلم وما تحته.</summary>
    public Guid? CostCenterId { get; init; }

    public ReportUnit Unit { get; init; } = ReportUnit.Default;
    /// <summary>عملة المبالغ. إذا لم تُرسل فالأساسية.</summary>
    public Guid? CurrencyId { get; init; }
}

/// <summary>حالة ترد في التقرير.</summary>
/// <param name="IsCompleting">الكمية التي تصل إليها منجزة.</param>
public sealed record OrderReportState(Guid Id, string Name, OrderDirection Direction, int Sequence, bool IsCompleting);

public sealed record OrderStateAmount(Guid StateId, decimal Quantity);

// ── الطلبيات ─────────────────────────────────────────────────────────────────

public sealed record OrdersReportFilter : OrderReportFilter
{
    /// <summary>true للأسطر التي عليها علامة مراجعة، و false للتي ليست عليها.</summary>
    public bool? IsChecked { get; init; }
    /// <summary>علامات كل المستخدمين، لا علامات المستخدم الحالي وحده.</summary>
    public bool AllUsersChecks { get; init; }
    public OrderStage? Stage { get; init; }
    /// <summary>المفتوحة التي فات موعد تسليمها المتفق عليه.</summary>
    public bool LateOnly { get; init; }
    /// <summary>لطلبيات البيع وحدها. كل قلم يُقارن بكل الموجود في مستودعه، ولو طلبه غيره.</summary>
    public OrderReadiness Readiness { get; init; }
    public bool WithItems { get; init; }
}

/// <param name="Quantity">بوحدة التقرير.</param>
/// <param name="Fulfilled">ما وصل إلى الحالة الأخيرة أو إلى حالة تُعدّ كميتها منجزة.</param>
/// <param name="Divided">ما انتقل إلى طلبيات مقسّمة.</param>
/// <param name="Net">بعد الحسم والإضافة والضريبة.</param>
/// <param name="RemainingNet">حصة الباقي من Net.</param>
/// <param name="Stock">الموجود الآن في مستودع القلم.</param>
public sealed record OrderItemRow(
    int Number, Guid MaterialId, string Code, string Name, string Unit, Guid StoreId, string StoreName, Guid CostCenterId, decimal Quantity, decimal Bonus, decimal Fulfilled,
    decimal Divided, decimal Remaining, decimal Price, decimal Net, decimal RemainingNet, decimal Stock, IReadOnlyList<OrderStateAmount> States, string Notes);

/// <summary>طلبية. كمياتها ومبالغها من أقلامها التي تحقق الشروط.</summary>
/// <param name="Percent">المنجز من المطلوب بعد ما قُسّم، من مئة.</param>
/// <param name="DaysLate">الأيام بعد الموعد المتفق عليه إذا بقي منها شيء، أو صفر.</param>
public sealed record OrderReportRow(
    Guid Id, int Number, Guid OrderTypeId, string OrderTypeName, OrderDirection Direction, DateTime Date, Guid CustomerId, string CustomerName, PaymentMethod PaymentMethod,
    Guid BranchId, OrderStatus Status, OrderApprovalState ApprovalState, OrderStage Stage, DateTime AgreedDeliveryDate, int DaysLate, decimal Quantity, decimal Fulfilled,
    decimal Divided, decimal Remaining, decimal Percent, decimal Net, decimal RemainingNet, string Notes, IReadOnlyList<OrderItemRow> Items)
{
    /// <summary>null إذا لم تُراجَع.</summary>
    public CheckMark? Check { get; init; }
}

/// <summary>ما في حالة من كميات وقيمتها.</summary>
public sealed record OrderStateTotal(Guid StateId, decimal Quantity, decimal Value, decimal CashValue, decimal CreditValue);

/// <summary>المجاميع دون ما انتقل إلى طلبيات مقسّمة، لأنه يُعدّ فيها.</summary>
/// <param name="Percent">مجموع المنجز على مجموع المطلوب، لا متوسط النسب.</param>
public sealed record OrdersReport(
    IReadOnlyList<OrderReportState> States, IReadOnlyList<OrderReportRow> Rows, IReadOnlyList<OrderStateTotal> StateTotals, decimal Quantity, decimal Fulfilled, decimal Remaining,
    decimal Percent, decimal Net, decimal RemainingNet);

// ── أرصدة الزبائن مع طلبياتهم ────────────────────────────────────────────────

/// <param name="SalesRemaining">قيمة ما بقي من طلبيات البيع.</param>
/// <param name="AccountBalance">رصيد حسابه من كل القيود المرحّلة: موجب إذا كان مديناً.</param>
public sealed record CustomerOrdersRow(
    Guid CustomerId, string CustomerName, Guid AccountId, int Orders, decimal SalesRemaining, decimal PurchaseRemaining, decimal AccountBalance)
{
    /// <summary>رصيده لو سُلّمت طلبياته واستُلمت كلها.</summary>
    public decimal FinalBalance => AccountBalance + SalesRemaining - PurchaseRemaining;
}

// ── الحركات ──────────────────────────────────────────────────────────────────

public sealed record OrderMovesFilter : OrderReportFilter
{
    /// <summary>تاريخ النقل.</summary>
    public DateTime? MovedFrom { get; init; }
    public DateTime? MovedTo { get; init; }
    /// <summary>الحالات التي نُقلت إليها.</summary>
    public IReadOnlyList<Guid>? ToStateIds { get; init; }
    /// <summary>دون دخول الأقلام الجديدة إلى الحالة الأولى.</summary>
    public bool WithoutStart { get; init; }
}

/// <param name="FromStateId">null لدخول القلم الجديد.</param>
/// <param name="Left">ما لم يصل بعد هذا النقل إلى الحالة نفسها من كمية القلم.</param>
/// <param name="BillId">الفاتورة المولّدة، أو فاتورة إخراج المناقلة.</param>
public sealed record OrderMoveRow(
    Guid OrderId, int OrderNumber, string OrderTypeName, DateTime OrderDate, string CustomerName, int ItemNumber, Guid MaterialId, string Code, string Name, string Unit,
    decimal Ordered, DateTime Date, Guid? FromStateId, string FromStateName, Guid ToStateId, string ToStateName, decimal Quantity, decimal Left, Guid? BillId, int? BillNumber,
    string Notes);

// ── مدة التنفيذ ──────────────────────────────────────────────────────────────

/// <param name="FirstDays">من تاريخ الطلبية إلى أول وصول إلى الحالة.</param>
/// <param name="LastDays">وإلى آخر وصول.</param>
/// <param name="Quantity">كل ما وصل إليها، ولو غادرها.</param>
public sealed record OrderStateTime(Guid StateId, int FirstDays, int LastDays, DateTime FirstDate, DateTime LastDate, decimal Quantity);

/// <param name="ActualDate">آخر إنجاز إذا أُنجزت كلها، أو يوم أنهاها المستخدم، وإلا فاليوم.</param>
public sealed record OrderLeadTimeRow(
    Guid OrderId, int Number, string OrderTypeName, DateTime Date, Guid CustomerId, string CustomerName, OrderStatus Status, bool IsFulfilled, decimal Quantity, decimal Fulfilled,
    decimal Remaining, DateTime AgreedDate, int AgreedDays, DateTime ActualDate, int ActualDays, IReadOnlyList<OrderStateTime> States)
{
    /// <summary>سالب إذا سبقت الموعد.</summary>
    public int Delay => ActualDays - AgreedDays;
}

public sealed record OrderLeadTimeReport(IReadOnlyList<OrderReportState> States, IReadOnlyList<OrderLeadTimeRow> Rows);

// ── الوثائق والموافقات ───────────────────────────────────────────────────────

public sealed record OrderDocumentsFilter : OrderReportFilter
{
    public IReadOnlyList<Guid>? DocumentIds { get; init; }
    /// <summary>true للطلبيات التي أُنجزت وثائقها المطلوبة كلها، و false للتي ينقصها شيء.</summary>
    public bool? IsComplete { get; init; }
}

public sealed record OrderDocumentMark(Guid DocumentId, string Name, bool IsAchieved, string Path);

/// <param name="Achieved">عدد المنجز من وثائق نمطها.</param>
public sealed record OrderDocumentsRow(
    Guid OrderId, int Number, string OrderTypeName, DateTime Date, string CustomerName, DateTime AgreedDeliveryDate, int Achieved, IReadOnlyList<OrderDocumentMark> Documents);

public sealed record OrderApprovalsFilter : OrderReportFilter
{
    /// <summary>صاحب الموافقة المطلوبة، أو من اتخذ القرار.</summary>
    public Guid? UserId { get; init; }
}

/// <param name="Order">ترتيبه في النمط.</param>
/// <param name="PreviousApproved">وافق كل من قبله في الترتيب.</param>
public sealed record WaitingApproval(Guid UserId, string UserName, int Order, bool PreviousApproved);

/// <summary>طلبية تنتظر موافقات، ومن لم يوافق منها بعد.</summary>
public sealed record WaitingOrderRow(
    Guid OrderId, int Number, string OrderTypeName, DateTime Date, string CustomerName, DateTime AgreedDeliveryDate, decimal Net, int Required, int Approved,
    IReadOnlyList<WaitingApproval> Waiting);

public sealed record OrderDecisionsFilter : OrderReportFilter
{
    public Guid? UserId { get; init; }
    /// <summary>كل القرارات وإلغاءاتها، وإلا فالموافقات القائمة وحدها.</summary>
    public bool WithHistory { get; init; }
}

public sealed record OrderDecisionRow(
    Guid OrderId, int Number, string OrderTypeName, DateTime OrderDate, string CustomerName, OrderStatus Status, DateTime Time, Guid UserId, string UserName, bool IsManager,
    bool ByAlternative, bool IsApproved, string Computer);

// ── الدفعات ──────────────────────────────────────────────────────────────────

public sealed record OrderPaymentsFilter : OrderReportFilter
{
    /// <summary>إذا لم تُرسل فكلها.</summary>
    public IReadOnlyList<SettlementState>? States { get; init; }
}

/// <summary>طلبية آجلة كلها، دون النظر إلى شروط الأقلام.</summary>
/// <param name="Paid">ما رُبط بدفعاتها.</param>
/// <param name="Billed">صافي الفواتير المولّدة منها.</param>
/// <param name="NextDueDate">أول استحقاق لم يُسدَّد.</param>
public sealed record OrderPaymentsRow(
    Guid OrderId, int Number, string OrderTypeName, OrderDirection Direction, DateTime Date, Guid CustomerId, string CustomerName, OrderStage Stage, decimal Net, decimal Paid,
    decimal Billed, SettlementState State, DateTime? NextDueDate)
{
    public decimal Remaining => Net - Paid;
}

/// <summary>التدفق المتوقع من دفعات الطلبيات الآجلة غير الملغاة. From و To على تاريخ الاستحقاق.</summary>
public sealed record OrderCashFlowFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public ReportPeriod Period { get; init; } = ReportPeriod.Monthly;
    public OrderDirection? Direction { get; init; }
    public Guid? OrderTypeId { get; init; }
    public Guid? CustomerId { get; init; }
}

/// <summary>بالعملة الأساسية.</summary>
/// <param name="Receipts">الباقي من دفعات طلبيات البيع.</param>
/// <param name="Payments">الباقي من دفعات طلبيات الشراء.</param>
public sealed record OrderCashPeriod(int Number, DateTime Start, DateTime End, decimal Receipts, decimal Payments, decimal Cumulative)
{
    public decimal Balance => Receipts - Payments;
}

/// <param name="Overdue">الباقي مما استحق قبل From: لنا ناقص علينا، وليس في Cumulative.</param>
public sealed record OrderCashFlowReport(IReadOnlyList<OrderCashPeriod> Periods, decimal Receipts, decimal Payments, decimal Overdue);

// ── الطلبية وفواتيرها ────────────────────────────────────────────────────────

public sealed record OrderBillItemRow(Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Bonus, decimal Price, decimal Net);

/// <summary>الطلبية نفسها، أو فاتورة منها بأقلام موادها.</summary>
public sealed record OrderBillRow(Guid Id, bool IsOrder, int Number, string TypeName, DateTime Date, decimal Quantity, decimal Net, string Notes, IReadOnlyList<OrderBillItemRow> Items);
