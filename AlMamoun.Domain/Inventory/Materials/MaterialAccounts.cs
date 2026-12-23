namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>حسابات المادة أو المجموعة لكل نمط فاتورة. الجدول: ma000</summary>
public class MaterialAccounts : AggregateRoot
{
    public int Type { get; private set; }
    public Guid ObjectId { get; private set; }  // ObjGUID
    public Guid BillTypeId { get; private set; }  // BillTypeGUID
    public Guid MaterialAccountId { get; private set; }  // MatAccGUID
    public Guid DiscountAccountId { get; private set; }  // DiscAccGUID
    public Guid ExtraAccountId { get; private set; }  // ExtraAccGUID
    public Guid VatAccountId { get; private set; }  // VATAccGUID
    public Guid StoreAccountId { get; private set; }  // StoreAccGUID
    public Guid CostAccountId { get; private set; }  // CostAccGUID
    public Guid BonusAccountId { get; private set; }  // BonusAccGUID
    public Guid BonusContraAccountId { get; private set; }  // BonusContraAccGUID
    public Guid CashAccountId { get; private set; }  // CashAccGUID

    private MaterialAccounts() { }

    public MaterialAccounts(Guid objectId)
    {
        ObjectId = NotEmpty(objectId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, Guid? billTypeId = null, Guid? materialAccountId = null, Guid? discountAccountId = null,
        Guid? extraAccountId = null, Guid? vatAccountId = null, Guid? storeAccountId = null,
        Guid? costAccountId = null, Guid? bonusAccountId = null, Guid? bonusContraAccountId = null,
        Guid? cashAccountId = null)
    {
        Type = type ?? Type;
        BillTypeId = billTypeId ?? BillTypeId;
        MaterialAccountId = materialAccountId ?? MaterialAccountId;
        DiscountAccountId = discountAccountId ?? DiscountAccountId;
        ExtraAccountId = extraAccountId ?? ExtraAccountId;
        VatAccountId = vatAccountId ?? VatAccountId;
        StoreAccountId = storeAccountId ?? StoreAccountId;
        CostAccountId = costAccountId ?? CostAccountId;
        BonusAccountId = bonusAccountId ?? BonusAccountId;
        BonusContraAccountId = bonusContraAccountId ?? BonusContraAccountId;
        CashAccountId = cashAccountId ?? CashAccountId;
    }
}
