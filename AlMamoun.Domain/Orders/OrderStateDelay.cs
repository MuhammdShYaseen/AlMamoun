namespace AlMamoun.Domain.Orders;

/// <summary>تأخر طلب في حالة. الجدول: OrdersStatesDelays000</summary>
public class OrderStateDelay : AggregateRoot
{
    public Guid OrderId { get; private set; }  // OrderGUID
    public Guid UserId { get; private set; }  // UserGUID
    public Guid StateId { get; private set; }  // StateGUID
    public int DelayDays { get; private set; }
    public Guid MaterialId { get; private set; }  // MaterialGUID
    public decimal DelayQuantity { get; private set; }
    public DateTime DateCreated { get; private set; } = NoDate;
    public bool IsUpdated { get; private set; }
    public bool PartiallyPosted { get; private set; }
    public bool NeverPostedFrom { get; private set; }

    private OrderStateDelay() { }

    public OrderStateDelay(Guid orderId, Guid stateId)
    {
        OrderId = NotEmpty(orderId);
        StateId = NotEmpty(stateId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? userId = null, int? delayDays = null, Guid? materialId = null, decimal? delayQuantity = null,
        DateTime? dateCreated = null, bool? isUpdated = null, bool? partiallyPosted = null,
        bool? neverPostedFrom = null)
    {
        UserId = userId ?? UserId;
        DelayDays = delayDays ?? DelayDays;
        MaterialId = materialId ?? MaterialId;
        DelayQuantity = delayQuantity ?? DelayQuantity;
        DateCreated = dateCreated ?? DateCreated;
        IsUpdated = isUpdated ?? IsUpdated;
        PartiallyPosted = partiallyPosted ?? PartiallyPosted;
        NeverPostedFrom = neverPostedFrom ?? NeverPostedFrom;
    }
}
