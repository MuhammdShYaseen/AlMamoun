namespace AlMamoun.Domain.Orders;

/// <summary>حركة كمية قلم طلب بين الحالات. الجدول: ori000</summary>
public class OrderItemMovement : AggregateRoot
{
    public int Number { get; private set; }
    public Guid OrderItemId { get; private set; }  // POIGUID
    public decimal Quantity { get; private set; }  // Qty
    public int Type { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid OrderId { get; private set; }  // POGUID
    public Guid BillId { get; private set; }  // BuGuid
    public Guid OrderStateId { get; private set; }  // TypeGuid
    public decimal BonusPostedQuantity { get; private set; }  // BonusPostedQty
    public bool IsRecycled { get; private set; }  // bIsRecycled

    private OrderItemMovement() { }

    public OrderItemMovement(Guid orderItemId, Guid orderId)
    {
        OrderItemId = NotEmpty(orderItemId);
        OrderId = NotEmpty(orderId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? quantity = null, int? type = null, DateTime? date = null, string? notes = null,
        Guid? billId = null, Guid? orderStateId = null, decimal? bonusPostedQuantity = null, bool? isRecycled = null)
    {
        Number = number ?? Number;
        Quantity = quantity ?? Quantity;
        Type = type ?? Type;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        BillId = billId ?? BillId;
        OrderStateId = orderStateId ?? OrderStateId;
        BonusPostedQuantity = bonusPostedQuantity ?? BonusPostedQuantity;
        IsRecycled = isRecycled ?? IsRecycled;
    }
}
