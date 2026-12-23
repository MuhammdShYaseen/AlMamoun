namespace AlMamoun.Domain.Orders;

/// <summary>حالة متاحة لنمط طلب. الجدول: OITVS000</summary>
public class OrderTypeState : AggregateRoot
{
    public Guid OrderStateId { get; private set; }  // ParentGuid
    public Guid OrderTypeId { get; private set; }  // OTGUID
    public bool Selected { get; private set; }
    public int SubStateNumber { get; private set; }  // SubSNumber
    public string Note { get; private set; } = string.Empty;
    public int StateOrder { get; private set; }

    private OrderTypeState() { }

    public OrderTypeState(Guid orderStateId, Guid orderTypeId)
    {
        OrderStateId = NotEmpty(orderStateId);
        OrderTypeId = NotEmpty(orderTypeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        bool? selected = null, int? subStateNumber = null, string? note = null, int? stateOrder = null)
    {
        Selected = selected ?? Selected;
        SubStateNumber = subStateNumber ?? SubStateNumber;
        Note = Limit(note, Note, 250);
        StateOrder = stateOrder ?? StateOrder;
    }
}
