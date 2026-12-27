namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>
/// حالات الطلب المتاحة لنمط. الجدول: btStateOrder000.
/// صيغة قديمة لا يقرؤها أي إجراء، وحلت محلها OrderTypeState. تبقى كما جاءت، وتُحذف مع النمط.
/// </summary>
public class BillTypeOrderState : AggregateRoot
{
    public Guid BillTypeId { get; private set; }  // btinGUID
    public bool PriceOffer { get; private set; }  // bPriceOffer
    public bool Approvment { get; private set; }  // bApprovment
    public bool Rejection { get; private set; }  // bRejection
    public bool Assembling { get; private set; }
    public bool FAssembling { get; private set; }
    public bool Finishing { get; private set; }  // bFinishing
    public bool Lock { get; private set; }  // bLock

    private BillTypeOrderState() { }

    public BillTypeOrderState(Guid billTypeId)
    {
        BillTypeId = NotEmpty(billTypeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        bool? priceOffer = null, bool? approvment = null, bool? rejection = null, bool? assembling = null,
        bool? fAssembling = null, bool? finishing = null, bool? @lock = null)
    {
        PriceOffer = priceOffer ?? PriceOffer;
        Approvment = approvment ?? Approvment;
        Rejection = rejection ?? Rejection;
        Assembling = assembling ?? Assembling;
        FAssembling = fAssembling ?? FAssembling;
        Finishing = finishing ?? Finishing;
        Lock = @lock ?? Lock;
    }
}
