namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>نمط مناقلة: نمطا فاتورتين، والاسم في كل منهما. الجدول: tt000</summary>
public class StoreTransferType : AggregateRoot
{
    public Guid OutTypeId { get; private set; }  // OutTypeGUID
    public Guid InTypeId { get; private set; }  // InTypeGUID
    public bool ExtraBelongsToIn { get; private set; }
    public bool ExtraBelongsToOut { get; private set; }
    public bool DiscountBelongsToIn { get; private set; }  // DiscBelongsToIn
    public bool DiscountBelongsToOut { get; private set; }  // DiscBelongsToOut
    public bool ClassBelongsToIn { get; private set; }
    public bool ClassBelongsToOut { get; private set; }

    private StoreTransferType() { }

    public StoreTransferType(Guid outTypeId, Guid inTypeId)
    {
        OutTypeId = NotEmpty(outTypeId);
        InTypeId = NotEmpty(inTypeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        bool? extraBelongsToIn = null, bool? extraBelongsToOut = null, bool? discountBelongsToIn = null,
        bool? discountBelongsToOut = null, bool? classBelongsToIn = null, bool? classBelongsToOut = null)
    {
        ExtraBelongsToIn = extraBelongsToIn ?? ExtraBelongsToIn;
        ExtraBelongsToOut = extraBelongsToOut ?? ExtraBelongsToOut;
        DiscountBelongsToIn = discountBelongsToIn ?? DiscountBelongsToIn;
        DiscountBelongsToOut = discountBelongsToOut ?? DiscountBelongsToOut;
        ClassBelongsToIn = classBelongsToIn ?? ClassBelongsToIn;
        ClassBelongsToOut = classBelongsToOut ?? ClassBelongsToOut;
    }

    /// <summary>الحسم والإضافة والفئة تُكتب في إحدى الفاتورتين أو كلتيهما حسب النمط، ولا تُقبل إذا كانت ستضيع.</summary>
    public void EnsureCarries(decimal discount, decimal extra, string? className) =>
        Ensure((discount == 0 || DiscountBelongsToIn || DiscountBelongsToOut) && (extra == 0 || ExtraBelongsToIn || ExtraBelongsToOut)
            && (string.IsNullOrEmpty(className) || ClassBelongsToIn || ClassBelongsToOut),
            "TransferValue", Messages.TransferValueNotCarried);
}
