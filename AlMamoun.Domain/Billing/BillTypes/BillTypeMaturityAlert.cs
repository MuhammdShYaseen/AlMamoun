namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>تنبيه استحقاق لنمط فاتورة. الجدول: MaturityBills000</summary>
public class BillTypeMaturityAlert : AggregateRoot
{
    public Guid BillTypeId { get; private set; }  // BillTypeGuid
    public string BillTypeName { get; private set; } = string.Empty;
    public int DaysCount { get; private set; }
    public int Type { get; private set; }
    public int IsChecked { get; private set; }

    private BillTypeMaturityAlert() { }

    public BillTypeMaturityAlert(Guid billTypeId)
    {
        BillTypeId = NotEmpty(billTypeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? billTypeName = null, int? daysCount = null, int? type = null, int? isChecked = null)
    {
        BillTypeName = Limit(billTypeName, BillTypeName, 250);
        DaysCount = daysCount ?? DaysCount;
        Type = type ?? Type;
        IsChecked = isChecked ?? IsChecked;
    }
}
