namespace AlMamoun.Domain.Orders;

/// <summary>دفعة مجدولة لطلب. الجدول: OrderPayments000</summary>
public class OrderPayment : AggregateRoot
{
    public Guid BillId { get; private set; }  // BillGuid
    public int Number { get; private set; }
    public DateTime PayDate { get; private set; } = NoDate;
    public decimal Value { get; private set; }
    public decimal Percentage { get; private set; }

    private OrderPayment() { }

    public OrderPayment(Guid billId)
    {
        BillId = NotEmpty(billId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? payDate = null, decimal? value = null, decimal? percentage = null)
    {
        Number = number ?? Number;
        PayDate = payDate ?? PayDate;
        Value = value ?? Value;
        Percentage = percentage ?? Percentage;
    }
}
