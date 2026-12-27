namespace AlMamoun.Domain.Customers;

/// <summary>إضافة نقاط لزبون أو صرفها، من غير نقاط مشترياته. الجدول: SCPointes000</summary>
public class LoyaltyPointTransaction : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public int SubscriptionNumber { get; private set; }  // CustomerNumber
    public decimal Added { get; private set; }  // PutPoint
    public decimal Spent { get; private set; }  // GetPoint
    public int CardNumber { get; private set; }  // CardID
    public DateTime Date { get; private set; } = NoDate;  // DateOfPointes
    public Guid BranchId { get; private set; }  // Branch
    public int BillNumber { get; private set; }  // BillNumber (float)
    public string Note { get; private set; } = string.Empty;

    private LoyaltyPointTransaction() { }

    /// <param name="cardNumber">رقم بطاقة الحسم، أو 0 إذا لم تكن للزبون بطاقة.</param>
    public LoyaltyPointTransaction(
        int number, int subscriptionNumber, int cardNumber, DateTime date, Guid branchId, decimal added, decimal spent, int billNumber, string? note)
    {
        Ensure(added >= 0 && spent >= 0 && (added > 0) != (spent > 0), "LoyaltyPointsValue", Messages.LoyaltyPointsInvalid);
        Number = number;
        SubscriptionNumber = subscriptionNumber;
        CardNumber = cardNumber;
        Date = date;
        BranchId = branchId;
        Added = added;
        Spent = spent;
        BillNumber = billNumber;
        Note = Limit(note, Note, 250);
    }

    /// <summary>أثر الحركة في الرصيد.</summary>
    public decimal Net => Added - Spent;
}
