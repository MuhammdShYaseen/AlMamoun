namespace AlMamoun.Domain.Orders;

/// <summary>مستخدم بديل للموافقات. الجدول: OrderAlternativeUsers000</summary>
public class OrderAlternativeUser : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public Guid UserId { get; private set; }  // UserGUID
    public Guid AlternativeUserId { get; private set; }  // AlternativeUserGUID
    public bool IsActive { get; private set; }
    public bool IsLimitedActive { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime ExpireDate { get; private set; } = NoDate;
    public int Type { get; private set; }
    public bool IsAllAvailableTypes { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, bool? isActive = null, bool? isLimitedActive = null,
        DateTime? startDate = null, DateTime? expireDate = null, int? type = null, bool? isAllAvailableTypes = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        IsActive = isActive ?? IsActive;
        IsLimitedActive = isLimitedActive ?? IsLimitedActive;
        StartDate = startDate ?? StartDate;
        ExpireDate = expireDate ?? ExpireDate;
        Type = type ?? Type;
        IsAllAvailableTypes = isAllAvailableTypes ?? IsAllAvailableTypes;
    }

    private readonly List<OrderAlternativeUserType> _types = [];

    public IReadOnlyList<OrderAlternativeUserType> Types => _types;

    public void AddType(OrderAlternativeUserType type)
    {
        type.AttachTo(Id);
        _types.Add(type);
    }

    public void RemoveType(Guid id) => _types.RemoveAll(x => x.Id == id);

    private OrderAlternativeUser() { }

    /// <param name="alreadyExists">هل توجد بطاقة أخرى للمستخدم والبديل نفسيهما؟</param>
    public OrderAlternativeUser(Guid userId, Guid alternativeUserId, bool alreadyExists)
    {
        Ensure(userId != Guid.Empty && alternativeUserId != Guid.Empty, "MamE0151", Messages.AlternativeUserRequired);
        Ensure(userId != alternativeUserId, "MamE0152", Messages.AlternativeUserIsSameUser);
        Ensure(!alreadyExists, "MamE0154", Messages.AlternativeUserExists);
        UserId = userId;
        AlternativeUserId = alternativeUserId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0147", Messages.AlternativeUserInUse);
}
