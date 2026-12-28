namespace AlMamoun.Domain.Orders;

/// <summary>بطاقة مستخدم ينوب عن آخر في الموافقة على الطلبيات. الجدول: OrderAlternativeUsers000</summary>
public class OrderAlternativeUser : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public Guid UserId { get; private set; }  // UserGUID
    public Guid AlternativeUserId { get; private set; }  // AlternativeUserGUID
    /// <summary>ينوب دائماً.</summary>
    public bool IsActive { get; private set; }
    /// <summary>ينوب بين التاريخين فقط.</summary>
    public bool IsLimitedActive { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    /// <summary>آخر يوم ينوب فيه.</summary>
    public DateTime ExpireDate { get; private set; } = NoDate;
    public OrderAlternativeKind Kind { get; private set; }  // Type
    public bool IsAllAvailableTypes { get; private set; }

    private readonly List<OrderAlternativeUserType> _types = [];

    /// <summary>الأنماط التي ينوب فيها، إذا لم تكن كلها.</summary>
    public IReadOnlyList<OrderAlternativeUserType> Types => _types;

    private OrderAlternativeUser() { }

    /// <param name="alreadyExists">هل توجد بطاقة أخرى للمستخدم والبديل نفسيهما؟</param>
    public OrderAlternativeUser(Guid userId, Guid alternativeUserId, bool alreadyExists, int number)
    {
        Ensure(userId != Guid.Empty && alternativeUserId != Guid.Empty, "MamE0151", Messages.AlternativeUserRequired);
        Ensure(userId != alternativeUserId, "MamE0152", Messages.AlternativeUserIsSameUser);
        Ensure(!alreadyExists, "MamE0154", Messages.AlternativeUserExists);
        UserId = userId;
        AlternativeUserId = alternativeUserId;
        Number = number;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    /// <param name="isUsed">وافق البديل بهذه البطاقة، فلا يتغير نوعها. المصدر: trg_OrderAlternativeUsers000_CheckConstraints.</param>
    /// <param name="typeIds">الأنماط، وتحل محل السابقة كلها.</param>
    public void Update(
        bool isUsed, OrderAlternativeKind? kind = null, bool? isActive = null, bool? isLimitedActive = null, DateTime? startDate = null,
        DateTime? expireDate = null, bool? isAllAvailableTypes = null, IReadOnlyCollection<Guid>? typeIds = null)
    {
        Ensure(!isUsed || kind is null || kind == Kind, "MamE0153", Messages.AlternativeUserKindLocked);
        Kind = kind ?? Kind;
        IsActive = isActive ?? IsActive;
        IsLimitedActive = isLimitedActive ?? IsLimitedActive;
        StartDate = startDate?.Date ?? StartDate;
        ExpireDate = expireDate?.Date ?? ExpireDate;
        IsAllAvailableTypes = isAllAvailableTypes ?? IsAllAvailableTypes;
        if (typeIds is not null)
        {
            _types.RemoveAll(t => !typeIds.Contains(t.OrderTypeId));
            _types.AddRange(typeIds.Except(_types.Select(t => t.OrderTypeId)).Select(id => new OrderAlternativeUserType(Id, id)).ToList());
        }
        Ensure(!IsLimitedActive || (StartDate != NoDate && StartDate <= ExpireDate), "AlternativePeriod", Messages.AlternativeUserPeriodInvalid);
        Ensure(IsAllAvailableTypes || _types.Count > 0, "AlternativeTypes", Messages.AlternativeUserTypesRequired);
    }

    /// <summary>هل ينوب عن هذا المستخدم الآن في هذه الموافقة؟</summary>
    public bool CanReplace(Guid userId, OrderAlternativeKind kind, Guid orderTypeId, DateTime now) =>
        UserId == userId && Kind == kind && (IsActive || (IsLimitedActive && now.Date >= StartDate.Date && now.Date <= ExpireDate.Date))
        && (IsAllAvailableTypes || _types.Any(t => t.OrderTypeId == orderTypeId));

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0147", Messages.AlternativeUserInUse);
}
