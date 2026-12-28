using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.DTOs.Orders;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو، والقائمة المرسلة تحل محل السابقة كلها.</summary>
public sealed record OrderTypeRequest
{
    /// <summary>للإضافة فقط.</summary>
    public OrderDirection Direction { get; init; } = OrderDirection.Sales;
    /// <summary>اسم النمط وبقية خيارات الفواتير فيه. حقل Kind لا أثر له.</summary>
    public BillTypeRequest? Options { get; init; }

    /// <summary>موعد التسليم المقترح: تاريخ الطلبية + هذه الأيام.</summary>
    public int? DeliveryDays { get; init; }
    public bool? CanPrepare { get; init; }
    public bool? CanGenerateBills { get; init; }
    /// <summary>نقل الكميات بين الحالات.</summary>
    public bool? CanPost { get; init; }
    /// <summary>تقسيم الطلبية إلى أكثر من طلبية.</summary>
    public bool? CanDivide { get; init; }
    /// <summary>لكل طلبية جدول زمني بمراحلها.</summary>
    public bool? UsesTimeSchedule { get; init; }

    /// <summary>الحالات التي تمر بها الطلبية، وترتيبها من ترتيب الحالات نفسها. في الإضافة: إذا لم تُرسل أُخذت كل حالات الجهة.</summary>
    public IReadOnlyList<OrderTypeStateItem>? States { get; init; }
    /// <summary>الوثائق المطلوبة.</summary>
    public IReadOnlyList<Guid>? DocumentIds { get; init; }
    /// <summary>من تلزم موافقتهم على طلبيات النمط الجديدة، بترتيبهم. الطلبيات القائمة لا تتغير إلا بـ orders/approvals/sync.</summary>
    public IReadOnlyList<Guid>? ApproverIds { get; init; }
    /// <summary>المستخدمون الذين تصلهم رسائل النمط.</summary>
    public IReadOnlyList<Guid>? MessageRecipientIds { get; init; }
}

public sealed record OrderTypeStateItem
{
    public required Guid StateId { get; init; }
    public string? Note { get; init; }
}

public sealed record OrderTypeResponse(
    Guid Id, OrderDirection Direction, string Name, string LatinName, string Abbreviation, int SortNumber, int DeliveryDays,
    bool UsesTimeSchedule, int StateCount);

/// <summary>بطاقة النمط كاملة.</summary>
public sealed record OrderTypeDetails(
    Guid Id, OrderDirection Direction, BillTypeDetails Options, int DeliveryDays, bool CanPrepare, bool CanGenerateBills, bool CanPost,
    bool CanDivide, bool UsesTimeSchedule, IReadOnlyList<OrderTypeStateResponse> States, IReadOnlyList<OrderDocumentResponse> Documents,
    IReadOnlyList<OrderUserName> Approvers, IReadOnlyList<OrderUserName> MessageRecipients);

/// <param name="IsInitial">تبدأ فيها الطلبية الجديدة.</param>
/// <param name="IsFinal">تنتهي الطلبية حين تصل إليها كل كمياتها.</param>
public sealed record OrderTypeStateResponse(OrderStateResponse State, string Note, bool IsInitial, bool IsFinal);
