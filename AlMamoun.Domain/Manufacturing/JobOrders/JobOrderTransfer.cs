namespace AlMamoun.Domain.Manufacturing.JobOrders;

/// <summary>مناقلة مواد لأمر تشغيل. الجدول: JocTrans000</summary>
public class JobOrderTransfer : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public int Security { get; private set; }  // Security (float)
    public Guid Source { get; private set; }  // Src
    public Guid Destination { get; private set; }  // Dest
    public Guid Store { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public Guid InBill { get; private set; }
    public Guid InBillType { get; private set; }
    public Guid OutBill { get; private set; }
    public Guid OutBillType { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, Guid? source = null, Guid? destination = null, Guid? store = null,
        DateTime? date = null, Guid? inBill = null, Guid? inBillType = null, Guid? outBill = null,
        Guid? outBillType = null, string? notes = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        Source = source ?? Source;
        Destination = destination ?? Destination;
        Store = store ?? Store;
        Date = date ?? Date;
        InBill = inBill ?? InBill;
        InBillType = inBillType ?? InBillType;
        OutBill = outBill ?? OutBill;
        OutBillType = outBillType ?? OutBillType;
        Notes = Limit(notes, Notes, 250);
    }
}
