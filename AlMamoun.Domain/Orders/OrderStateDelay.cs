namespace AlMamoun.Domain.Orders;

/// <summary>تأخر مادة من طلبية في حالة، أو تأخر الطلبية كلها عن موعد تسليمها. نتيجة آخر حساب لكل مستخدم. الجدول: OrdersStatesDelays000</summary>
public class OrderStateDelay : AggregateRoot
{
    public Guid OrderId { get; private set; }  // OrderGUID
    public Guid UserId { get; private set; }  // UserGUID
    /// <summary>فارغ مع المادة إذا كان التأخر عن موعد التسليم المتفق عليه.</summary>
    public Guid StateId { get; private set; }  // StateGUID
    public int DelayDays { get; private set; }
    public Guid MaterialId { get; private set; }  // MaterialGUID
    public decimal DelayQuantity { get; private set; }
    public DateTime DateCreated { get; private set; } = NoDate;
    /// <summary>كان في الحساب السابق أيضاً.</summary>
    public bool WasKnown { get; private set; }  // IsUpdated
    public bool IsPartiallyPassed { get; private set; }  // PartiallyPosted
    public bool IsNeverPassed { get; private set; }  // NeverPostedFrom

    private OrderStateDelay() { }

    public OrderStateDelay(OrderDelay delay, Guid userId, bool wasKnown, DateTime now)
    {
        OrderId = NotEmpty(delay.OrderId);
        UserId = userId;
        StateId = delay.StateId;
        MaterialId = delay.MaterialId;
        DelayDays = delay.Days;
        DelayQuantity = delay.Quantity;
        WasKnown = wasKnown;
        IsPartiallyPassed = delay.StateId != Guid.Empty && delay.IsPartiallyPassed;
        IsNeverPassed = delay.StateId != Guid.Empty && !delay.IsPartiallyPassed;
        DateCreated = now;
    }

    public bool IsSameAs(OrderDelay delay) => OrderId == delay.OrderId && StateId == delay.StateId && MaterialId == delay.MaterialId;
}
