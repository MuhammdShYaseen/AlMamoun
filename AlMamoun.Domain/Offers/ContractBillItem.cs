namespace AlMamoun.Domain.Offers;

/// <summary>قلم فاتورة محسوب ضمن عقد. الجدول: ContractBillItems000</summary>
public class ContractBillItem : AggregateRoot
{
    public Guid ContractItemId { get; private set; }  // ContractItemGuid
    public Guid BillItemId { get; private set; }  // BillItemGuid

    /// <summary>حصة العقد من حسم القلم، وهي جزء منه.</summary>
    public decimal Discount { get; private set; }

    private ContractBillItem() { }

    /// <param name="itemDiscount">حسم القلم كله.</param>
    public ContractBillItem(Guid contractItemId, Guid billItemId, decimal discount, decimal itemDiscount)
    {
        ContractItemId = NotEmpty(contractItemId);
        BillItemId = NotEmpty(billItemId);
        Ensure(discount >= 0 && discount <= itemDiscount + Tolerance.Price, "ContractDiscount", Messages.ContractDiscountInvalid);
        Discount = discount;
    }
}
