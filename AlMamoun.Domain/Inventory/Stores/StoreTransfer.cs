using AlMamoun.Domain.Billing.Bills;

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

    /// <summary>كل قلم يخرج من مستودع ويدخل إلى مستودع آخر.</summary>
    /// <param name="inBill">أقلامها بترتيب أقلام فاتورة الإخراج.</param>
    public static void EnsureStoresDiffer(Bill outBill, Bill inBill) =>
        Ensure(outBill.Items.Zip(inBill.Items).All(p => outBill.StoreOf(p.First) != inBill.StoreOf(p.Second)),
            "TransferStores", Messages.TransferStoresSame);
}
