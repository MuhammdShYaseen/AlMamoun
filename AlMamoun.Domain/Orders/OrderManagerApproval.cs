namespace AlMamoun.Domain.Orders;

/// <summary>موافقة مدير المبيعات أو المشتريات على طلبية، وتغني عن بقية الموافقات. الجدول: MGRAPP000</summary>
public class OrderManagerApproval : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID
    public Guid OrderId { get; private set; }  // OrderGUID
    public DateTime ApprovalDate { get; private set; } = NoDate;

    private OrderManagerApproval() { }

    public OrderManagerApproval(Guid orderId, Guid userId, DateTime date)
    {
        OrderId = NotEmpty(orderId);
        UserId = NotEmpty(userId);
        ApprovalDate = date;
    }
}
