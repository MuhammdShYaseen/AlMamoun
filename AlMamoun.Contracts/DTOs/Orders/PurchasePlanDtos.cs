namespace AlMamoun.Contracts.DTOs.Orders;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record PurchasePlanRequest
{
    /// <summary>إذا لم يُرسل فهو رقم الخطة.</summary>
    public string? Code { get; init; }
    /// <summary>من بطاقات الزبائن.</summary>
    public Guid? SupplierId { get; init; }
    /// <summary>نمط طلبية الشراء التي ستُولَّد.</summary>
    public Guid? OrderTypeId { get; init; }
    public DateTime? Date { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public string? Notes { get; init; }
    /// <summary>true: يُشترى ما لا يتوفر فقط. false: كل ما بقي من أقلام الطلبيات.</summary>
    public bool? OnlyShortage { get; init; }
    /// <summary>مع OnlyShortage: يُحسب المتوفر في مستودع كل قلم وحده، لا في المستودعات كلها. لا يُحفظ.</summary>
    public bool PerStore { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها، وتُحسب كمياتها من جديد.</summary>
    public IReadOnlyList<PurchasePlanLine>? Items { get; init; }
}

/// <summary>قلم من طلبية بيع. لا يكون في خطتين.</summary>
public sealed record PurchasePlanLine
{
    public required Guid OrderId { get; init; }
    /// <summary>رقم القلم في الطلبية.</summary>
    public required int ItemNumber { get; init; }
    /// <summary>بالوحدة الأولى. إذا لم تُرسل حُسبت.</summary>
    public decimal? Quantity { get; init; }
    /// <summary>متى يلزم أن يكون جاهزاً. إذا لم يُرسل فهو موعد التسليم المتفق عليه في طلبيته.</summary>
    public DateTime? PreparationDate { get; init; }
}

/// <param name="PurchaseOrderId">طلبية الشراء المولّدة، أو null.</param>
public sealed record PurchasePlanSummary(
    Guid Id, int Number, string Code, DateTime Date, Guid SupplierId, string SupplierName, Guid OrderTypeId, string OrderTypeName, bool OnlyShortage,
    int ItemCount, Guid? PurchaseOrderId, int? PurchaseOrderNumber, string Notes);

public sealed record PurchasePlanDetails(PurchasePlanSummary Plan, Guid CurrencyId, decimal CurrencyRate, IReadOnlyList<PurchasePlanItemResponse> Items);

/// <summary>الكميات بالوحدة الأولى.</summary>
/// <param name="Ordered">كمية القلم في طلبية البيع.</param>
/// <param name="Quantity">ما سيُشترى له.</param>
public sealed record PurchasePlanItemResponse(
    Guid OrderId, int OrderNumber, string CustomerName, int ItemNumber, Guid MaterialId, string MaterialCode, string MaterialName, decimal Ordered,
    decimal Quantity, DateTime PreparationDate);

public sealed record PurchaseCandidateFilter
{
    public Guid? OrderTypeId { get; init; }
    public Guid? CustomerId { get; init; }
    public Guid? MaterialId { get; init; }
    /// <summary>المجموعة وما تحتها.</summary>
    public Guid? MaterialGroupId { get; init; }
    /// <summary>المستودع وما تحته.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>تاريخ الطلبية.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
}

/// <summary>قلم من طلبية بيع مفتوحة اكتملت موافقاتها، ليس في خطة شراء. الكميات بالوحدة الأولى.</summary>
/// <param name="Remaining">ما لم يصل منه إلى الحالة الأخيرة.</param>
/// <param name="Stock">الموجود من المادة في المستودعات كلها.</param>
/// <param name="Shortage">ما ينقص من المادة لتغطية كل طلبيات البيع المفتوحة، لا هذا القلم وحده.</param>
public sealed record PurchaseCandidate(
    Guid OrderId, int OrderNumber, string OrderTypeName, DateTime Date, string CustomerName, int ItemNumber, Guid MaterialId, string MaterialCode,
    string MaterialName, Guid StoreId, decimal Quantity, decimal Remaining, decimal Stock, decimal Shortage, DateTime AgreedDeliveryDate);

/// <summary>توليد طلبية الشراء من الخطة. أقلام المادة الواحدة في المستودع الواحد تجتمع.</summary>
public sealed record PurchasePlanOrderRequest
{
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    public PaymentMethod PaymentMethod { get; init; } = PaymentMethod.Credit;
    /// <summary>مستودع واحد لكل المواد. إذا لم يُرسل فمستودع كل قلم في طلبية البيع.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>سعر الوحدة الأولى بعملة الخطة. ما لا يُرسل سعره: السعر الافتراضي في نمط الطلبية، وإلا فآخر سعر شراء.</summary>
    public IReadOnlyList<PurchasePrice> Prices { get; init; } = [];
}

public sealed record PurchasePrice(Guid MaterialId, decimal Price);
