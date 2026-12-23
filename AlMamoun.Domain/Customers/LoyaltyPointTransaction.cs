namespace AlMamoun.Domain.Customers;

/// <summary>حركة نقاط زبون. الجدول: SCPointes000</summary>
public class LoyaltyPointTransaction : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public int CustomerNumber { get; private set; }
    public decimal PutPoint { get; private set; }
    public decimal GetPoint { get; private set; }
    public int CardId { get; private set; }  // CardID
    public DateTime DateOfPointes { get; private set; } = NoDate;
    public Guid Branch { get; private set; }
    public int BillNumber { get; private set; }  // BillNumber (float)
    public string Note { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? customerNumber = null, decimal? putPoint = null, decimal? getPoint = null,
        int? cardId = null, DateTime? dateOfPointes = null, Guid? branch = null, int? billNumber = null,
        string? note = null)
    {
        Number = number ?? Number;
        CustomerNumber = customerNumber ?? CustomerNumber;
        PutPoint = putPoint ?? PutPoint;
        GetPoint = getPoint ?? GetPoint;
        CardId = cardId ?? CardId;
        DateOfPointes = dateOfPointes ?? DateOfPointes;
        Branch = branch ?? Branch;
        BillNumber = billNumber ?? BillNumber;
        Note = Limit(note, Note, 250);
    }
}
