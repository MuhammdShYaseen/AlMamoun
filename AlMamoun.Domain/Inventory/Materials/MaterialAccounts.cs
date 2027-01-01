namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>حسابات المادة أو المجموعة أو المستخدم لكل نمط فاتورة. الجدول: ma000</summary>
public class MaterialAccounts : AggregateRoot
{
    public MaterialAccountsOwner Type { get; private set; }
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

    public MaterialAccounts(MaterialAccountsOwner type, Guid objectId, Guid billTypeId)
    {
        Type = type;
        ObjectId = NotEmpty(objectId);
        BillTypeId = NotEmpty(billTypeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialAccountId = null, Guid? discountAccountId = null,
        Guid? extraAccountId = null, Guid? vatAccountId = null, Guid? storeAccountId = null,
        Guid? costAccountId = null, Guid? bonusAccountId = null, Guid? bonusContraAccountId = null,
        Guid? cashAccountId = null)
    {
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

    /// <summary>نسخة لصاحب آخر. المصدر: prcCopyMatAcc و prcUpdatePrGrAccounts.</summary>
    public MaterialAccounts CopyTo(MaterialAccountsOwner type, Guid objectId)
    {
        var copy = new MaterialAccounts(type, objectId, BillTypeId);
        copy.Update(MaterialAccountId, DiscountAccountId, ExtraAccountId, VatAccountId, StoreAccountId, CostAccountId,
            BonusAccountId, BonusContraAccountId, CashAccountId);
        return copy;
    }

    /// <summary>يستبدل حساباً بآخر أينما ورد. المصدر: prcAccount_UpdateMatAcc.</summary>
    public void ReplaceAccount(Guid from, Guid to)
    {
        Update(New(MaterialAccountId), New(DiscountAccountId), New(ExtraAccountId), New(VatAccountId), New(StoreAccountId),
            New(CostAccountId), New(BonusAccountId), New(BonusContraAccountId), New(CashAccountId));

        Guid New(Guid current) => current == from ? to : current;
    }
}
