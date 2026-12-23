namespace AlMamoun.Domain.Customers;

/// <summary>مشتريات زبون ضمن برنامج النقاط. الجدول: SCPurchases000</summary>
public class LoyaltyPurchase : AggregateRoot
{
    public int CustomerNumber { get; private set; }
    public decimal TotalBuy { get; private set; }
    public int CardId { get; private set; }  // CardID
    public DateTime DateOfBuy { get; private set; } = NoDate;
    public Guid Branch { get; private set; }
    public int BillNumber { get; private set; }  // BillNumber (float)
    public Guid OrderId { get; private set; }  // OrderID
    public int Points { get; private set; }
    public int Type { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? customerNumber = null, decimal? totalBuy = null, int? cardId = null, DateTime? dateOfBuy = null,
        Guid? branch = null, int? billNumber = null, Guid? orderId = null, int? points = null, int? type = null)
    {
        CustomerNumber = customerNumber ?? CustomerNumber;
        TotalBuy = totalBuy ?? TotalBuy;
        CardId = cardId ?? CardId;
        DateOfBuy = dateOfBuy ?? DateOfBuy;
        Branch = branch ?? Branch;
        BillNumber = billNumber ?? BillNumber;
        OrderId = orderId ?? OrderId;
        Points = points ?? Points;
        Type = type ?? Type;
    }
}
