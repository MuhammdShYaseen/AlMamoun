namespace AlMamoun.Domain.Offers;

/// <summary>نمط فاتورة للعرض القديم. الجدول: smBt000</summary>
public class LegacySpecialOfferBillType : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid BillTypeId { get; private set; }  // BtGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? billTypeId = null)
    {
        BillTypeId = billTypeId ?? BillTypeId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
