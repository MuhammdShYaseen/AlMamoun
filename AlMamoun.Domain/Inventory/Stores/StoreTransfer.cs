namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>مناقلة بين مستودعين. الجدول: ts000</summary>
public class StoreTransfer : AggregateRoot
{
    public Guid OutBillId { get; private set; }  // OutBillGUID
    public Guid InBillId { get; private set; }  // InBillGUID
    public Guid FinalBillId { get; private set; }  // FinalBillGuid

    private StoreTransfer() { }

    public StoreTransfer(Guid outBillId, Guid inBillId)
    {
        OutBillId = NotEmpty(outBillId);
        InBillId = NotEmpty(inBillId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? finalBillId = null)
    {
        FinalBillId = finalBillId ?? FinalBillId;
    }
}
