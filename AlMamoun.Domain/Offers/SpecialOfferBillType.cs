namespace AlMamoun.Domain.Offers;

/// <summary>نمط فاتورة يطبق عليه العرض. الجدول: SOBillTypes000</summary>
public class SpecialOfferBillType : Entity
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public Guid BillTypeId { get; private set; }  // BillTypeGUID

    private SpecialOfferBillType() { }

    public SpecialOfferBillType(Guid billTypeId)
    {
        BillTypeId = NotEmpty(billTypeId);
    }

    internal static SpecialOfferBillType FromLegacy(LegacySpecialOfferBillType old)
    {
        var billType = new SpecialOfferBillType { BillTypeId = old.BillTypeId };
        billType.UseId(old.Id);
        return billType;
    }

    internal void AttachTo(Guid parentId)
    {
        SpecialOfferId = parentId;
    }
}
