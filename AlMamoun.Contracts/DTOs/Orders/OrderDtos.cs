using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.DTOs.Orders;

public sealed record OrderRequest
{
    /// <summary>
    /// الطلبية نفسها، كالفاتورة. BillTypeId هو نمط الطلبيات. لا تقبل أرقاماً تسلسلية: هذه تُحدد عند التسليم.
    /// </summary>
    public required BillRequest Order { get; init; }
    public OrderInfoRequest? Info { get; init; }
}

/// <summary>الحقل الذي لا يُرسل يبقى كما هو. مواعيد التسليم في الطلبية الجديدة بعد أيام التسليم في النمط، والبقية تاريخ الطلبية.</summary>
public sealed record OrderInfoRequest
{
    public DateTime? SuggestedShippingDate { get; init; }
    public DateTime? SuggestedArrivalDate { get; init; }
    public DateTime? SuggestedDeliveryDate { get; init; }
    public DateTime? AgreedShippingDate { get; init; }
    public DateTime? AgreedArrivalDate { get; init; }
    public DateTime? AgreedDeliveryDate { get; init; }
    public DateTime? ApprovalDate { get; init; }
    public DateTime? ExpectedDeliveryDate { get; init; }
    public DateTime? ExpectedDate { get; init; }
    public string? ShippingCondition { get; init; }
    public string? ShippingType { get; init; }
    public string? ShippingCompany { get; init; }
    public string? DeliveryConditions { get; init; }
    public string? ArrivalPosition { get; init; }
    public string? Bank { get; init; }
    public string? AccountNumber { get; init; }
    public string? CreditNumber { get; init; }
    public string? TextField1 { get; init; }
    public string? TextField2 { get; init; }
    public string? TextField3 { get; init; }
    public string? TextField4 { get; init; }
}

public sealed record OrderInfoResponse(
    DateTime SuggestedShippingDate, DateTime SuggestedArrivalDate, DateTime SuggestedDeliveryDate, DateTime AgreedShippingDate,
    DateTime AgreedArrivalDate, DateTime AgreedDeliveryDate, DateTime ApprovalDate, DateTime ExpectedDeliveryDate, DateTime? ExpectedDate,
    string ShippingCondition, string ShippingType, string ShippingCompany, string DeliveryConditions, string ArrivalPosition, string Bank,
    string AccountNumber, string CreditNumber, string TextField1, string TextField2, string TextField3, string TextField4);

public sealed record OrderFilter
{
    public OrderDirection? Direction { get; init; }
    public Guid? OrderTypeId { get; init; }
    public Guid? CustomerId { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public int? Number { get; init; }
    public Guid? BranchId { get; init; }
    public OrderStatus? Status { get; init; }
    /// <summary>الطلبيات التي لها كمية في هذه الحالة.</summary>
    public Guid? StateId { get; init; }
    /// <summary>الطلبيات المفتوحة التي لم يوافق عليها هذا المستخدم بعد، وموافقته مطلوبة.</summary>
    public Guid? AwaitingUserId { get; init; }
    /// <summary>شرط محفوظ على الطلبيات.</summary>
    public Guid? ConditionId { get; init; }
}

/// <param name="NetTotal">بالعملة الأساسية.</param>
public sealed record OrderSummary(
    Guid Id, int Number, DateTime Date, Guid OrderTypeId, OrderDirection Direction, Guid CustomerId, string CustomerName, decimal NetTotal,
    OrderStatus Status, OrderApprovalState ApprovalState, DateTime? AgreedDeliveryDate, Guid BranchId, string Notes);

/// <param name="FinishDate">null ما دامت مفتوحة أو ملغاة.</param>
/// <param name="ParentId">الطلبية التي قُسّمت منها.</param>
/// <param name="States">الحالات التي تمر بها، بترتيبها.</param>
public sealed record OrderDetails(
    BillResponse Order, OrderDirection Direction, OrderStatus Status, OrderApprovalState ApprovalState, DateTime? FinishDate, OrderInfoResponse Info, Guid? ParentId,
    IReadOnlyList<OrderStateResponse> States, IReadOnlyList<OrderItemProgressResponse> Items, IReadOnlyList<OrderDocumentStatus> Documents);

/// <summary>أين وصل قلم. الكميات بوحدة القلم.</summary>
/// <param name="Delivered">ما خرج أو دخل بفواتير.</param>
/// <param name="Achieved">ما وصل إلى الحالة الأخيرة.</param>
/// <param name="Divided">ما انتقل إلى طلبيات مقسّمة.</param>
public sealed record OrderItemProgressResponse(
    int Number, Guid MaterialId, decimal Quantity, decimal Delivered, decimal Achieved, decimal Divided, decimal BonusQuantity,
    decimal BonusDelivered, IReadOnlyList<OrderStateQuantity> States);

/// <param name="Available">ما يمكن نقله منها.</param>
public sealed record OrderStateQuantity(Guid StateId, decimal Quantity, decimal Available);

/// <param name="IsRequired">مطلوبة في النمط.</param>
/// <param name="Path">مكان ملف الوثيقة كما كتبه المستخدم. لا يُقرأ.</param>
public sealed record OrderDocumentStatus(Guid DocumentId, string Name, bool IsRequired, bool IsAchieved, string Path);

public sealed record OrderDocumentUpdate
{
    public required Guid DocumentId { get; init; }
    public required bool IsAchieved { get; init; }
    public string? Path { get; init; }
}

/// <summary>طلبية جديدة ببعض كميات هذه.</summary>
public sealed record OrderDivideRequest
{
    /// <summary>نمط الطلبية الجديدة، من الجهة نفسها. إذا لم يُرسل فهو نمط الأصل.</summary>
    public Guid? OrderTypeId { get; init; }
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    /// <summary>إذا لم يُرسل فهو زبون الأصل.</summary>
    public Guid? CustomerId { get; init; }
    public Guid? StoreId { get; init; }
    public string? Notes { get; init; }
    /// <summary>إذا لم تُرسل: كل ما بقي في الحالة الأولى.</summary>
    public IReadOnlyList<OrderItemPart>? Items { get; init; }
}

/// <summary>جزء من قلم، بوحدة القلم.</summary>
public sealed record OrderItemPart
{
    /// <summary>رقم القلم في الطلبية.</summary>
    public required int Number { get; init; }
    public required decimal Quantity { get; init; }
    public decimal BonusQuantity { get; init; }
}

/// <summary>طلبية وما قُسّم منها.</summary>
public sealed record OrderNode(
    Guid Id, int Number, DateTime Date, Guid OrderTypeId, string OrderTypeName, string CustomerName, OrderStatus Status, IReadOnlyList<OrderNode> Children);
