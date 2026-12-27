using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Orders;

/// <summary>حالة متاحة لنمط طلبيات. الجدول: OITVS000</summary>
public class OrderTypeState : AggregateRoot
{
    public Guid OrderStateId { get; private set; }  // ParentGuid
    public Guid OrderTypeId { get; private set; }  // OTGUID
    public bool Selected { get; private set; }
    /// <summary>لا يستعمله أي إجراء في القاعدة الأصلية. يبقى كما جاء.</summary>
    public int SubStateNumber { get; private set; }  // SubSNumber
    public string Note { get; private set; } = string.Empty;
    /// <summary>موقع الحالة بين حالات النمط، من 1. يتبع ترتيب الحالات نفسها.</summary>
    public int StateOrder { get; private set; }

    private OrderTypeState() { }

    public OrderTypeState(BillType orderType, OrderState state)
    {
        OrderTypeId = orderType.Id;
        OrderStateId = state.Id;
        Select(orderType, state);
    }

    public void Select(BillType orderType, OrderState state)
    {
        Ensure(orderType.OrderDirection == state.Direction, "OrderStateDirection", Messages.OrderStateDirectionMismatch, state.Name, orderType.Name);
        Selected = true;
    }

    public void MoveTo(int stateOrder) => StateOrder = stateOrder;

    public void SetNote(string? note) => Note = Limit(note, Note, 250);
}
