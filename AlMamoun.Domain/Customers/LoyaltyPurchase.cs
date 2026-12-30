using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Customers;

/// <summary>فاتورة مبيع أو مرتجعه ضمن برنامج النقاط. الجدول: SCPurchases000</summary>
/// <remarks>ترتبط بالفاتورة في BillRel000. وما جاء من طلبية نقطة بيع فمعرّفها في OrderId.</remarks>
public class LoyaltyPurchase : AggregateRoot
{
    public int SubscriptionNumber { get; private set; }  // CustomerNumber
    /// <summary>صافي الفاتورة بالعملة الأساسية، وسالب في المرتجع.</summary>
    public decimal TotalBuy { get; private set; }
    public int CardNumber { get; private set; }  // CardID
    public DateTime Date { get; private set; } = NoDate;  // DateOfBuy
    public Guid BranchId { get; private set; }  // Branch
    public int BillNumber { get; private set; }  // BillNumber (float)
    public Guid OrderId { get; private set; }  // OrderID
    /// <summary>سالبة في المرتجع.</summary>
    public int Points { get; private set; }

    /// <summary>رقم لا يقرؤه أي إجراء في الأصل، فيُحفظ كما جاء.</summary>
    public int Type { get; private set; }

    private LoyaltyPurchase() { }

    /// <param name="cardNumber">رقم بطاقة الحسم، أو 0 إذا لم تكن للزبون بطاقة.</param>
    /// <param name="points">النقاط دون إشارة: تُضاف في المبيع وتُخصم في المرتجع.</param>
    public LoyaltyPurchase(int subscriptionNumber, int cardNumber, int points, Bill bill, BillType billType)
    {
        Ensure(points >= 0, "LoyaltyPointsValue", Messages.LoyaltyPointsInvalid);
        SubscriptionNumber = subscriptionNumber;
        CardNumber = cardNumber;
        Points = points * SignOf(billType);
        Follow(bill, billType);
    }

    /// <summary>يأخذ من الفاتورة مبلغها وتاريخها ورقمها وفرعها. النقاط تبقى كما أُدخلت.</summary>
    public void Follow(Bill bill, BillType billType)
    {
        TotalBuy = bill.NetTotal * SignOf(billType);
        Date = bill.Date;
        BranchId = bill.BranchId;
        BillNumber = bill.Number;
    }

    /// <summary>بعد إعادة ترقيم الفواتير.</summary>
    public void ChangeBillNumber(int number) => BillNumber = number;

    private static int SignOf(BillType type)
    {
        Ensure(!type.IsOrder && type.Kind is BillKind.Sale or BillKind.SaleReturn, "LoyaltyBillKind", Messages.LoyaltyBillKind, type.Name);
        return type.Kind == BillKind.Sale ? 1 : -1;
    }
}
