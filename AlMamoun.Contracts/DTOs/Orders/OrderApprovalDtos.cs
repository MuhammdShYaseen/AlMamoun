namespace AlMamoun.Contracts.DTOs.Orders;

public sealed record OrderApprovalRequest
{
    /// <summary>من يتخذ القرار. يلزم ما دام البرنامج بلا تسجيل دخول، ولا أثر له بعده.</summary>
    public Guid? UserId { get; init; }
    /// <summary>false تلغي موافقة سابقة، ومعها ما جاء بعدها إلا إذا منع ذلك خيار الملف LaterApprovalsAreKept.</summary>
    public required bool IsApproved { get; init; }
    /// <summary>القرار بصفة مدير المبيعات أو المشتريات.</summary>
    public bool AsManager { get; init; }
    /// <summary>للبديل عن أكثر من مستخدم: عمن ينوب. إذا لم يُرسل: موافقته هو، ثم أول من ينوب عنه.</summary>
    public Guid? ForUserId { get; init; }
}

/// <param name="History">كل القرارات، الأحدث أولاً.</param>
public sealed record OrderApprovalsResponse(
    OrderApprovalState State, IReadOnlyList<OrderApprovalResponse> Approvals, IReadOnlyList<OrderDecisionResponse> History);

/// <summary>موافقة مطلوبة، أو موافقة المدير.</summary>
/// <param name="Order">ترتيبه في النمط. صفر للمدير.</param>
/// <param name="DecidedAt">null إذا لم يتخذ قراراً.</param>
/// <param name="DecidedById">من وافق أو ألغى، ولو كان بديلاً.</param>
/// <param name="Alternatives">من يستطيعون الموافقة عنه الآن.</param>
public sealed record OrderApprovalResponse(
    bool IsManager, int Order, Guid UserId, string UserName, bool IsApproved, DateTime? DecidedAt, Guid? DecidedById, string DecidedByName,
    bool ByAlternative, IReadOnlyList<OrderUserName> Alternatives);

/// <param name="ForUserId">صاحب الموافقة.</param>
public sealed record OrderDecisionResponse(
    DateTime Time, bool IsManager, Guid ForUserId, Guid UserId, string UserName, bool IsApproved, string Computer);

public sealed record OrderUserName(Guid UserId, string LoginName);

/// <summary>تطبيق موافقي الأنماط الحاليين على الطلبيات المفتوحة التي تختلف عنها.</summary>
public sealed record OrderApprovalSyncRequest
{
    public Guid? OrderTypeId { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>الطلبيات التي لا موافقات لها.</summary>
    public bool IncludeMissing { get; init; } = true;
    /// <summary>الطلبيات التي لم يوافق عليها أحد.</summary>
    public bool IncludeNotApproved { get; init; } = true;
    /// <summary>الطلبيات التي وافق عليها بعضهم.</summary>
    public bool IncludePartiallyApproved { get; init; }
    /// <summary>في الموافق عليها جزئياً: تبقى موافقة من ما زال مطلوباً. false تبدأ الموافقات من جديد.</summary>
    public bool KeepsApprovals { get; init; } = true;
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record OrderAlternativeUserRequest
{
    /// <summary>للإضافة فقط.</summary>
    public Guid? UserId { get; init; }
    /// <summary>للإضافة فقط: من ينوب عنه.</summary>
    public Guid? AlternativeUserId { get; init; }
    /// <summary>لا يتغير بعد أول موافقة بالبطاقة.</summary>
    public OrderAlternativeKind? Kind { get; init; }
    /// <summary>ينوب دائماً.</summary>
    public bool? IsActive { get; init; }
    /// <summary>ينوب من StartDate حتى نهاية EndDate.</summary>
    public bool? IsActiveInPeriod { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    /// <summary>ينوب في كل أنماط الطلبيات.</summary>
    public bool? AllTypes { get; init; }
    /// <summary>الأنماط التي ينوب فيها إذا لم تكن كلها. القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<Guid>? OrderTypeIds { get; init; }
}

public sealed record OrderAlternativeUserResponse(
    Guid Id, int Number, Guid UserId, string UserName, Guid AlternativeUserId, string AlternativeUserName, OrderAlternativeKind Kind,
    bool IsActive, bool IsActiveInPeriod, DateTime? StartDate, DateTime? EndDate, bool AllTypes, IReadOnlyList<Guid> OrderTypeIds);
