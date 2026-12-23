namespace AlMamoun.Domain.Offers;

/// <summary>قلم فاتورة محسوب ضمن عقد. الجدول: ContractBillItems000</summary>
public class ContractBillItem : AggregateRoot
{
    public Guid ContractItemId { get; private set; }  // ContractItemGuid
    public Guid BillItemId { get; private set; }  // BillItemGuid
    public decimal Discount { get; private set; }

    private ContractBillItem() { }

    public ContractBillItem(Guid contractItemId, Guid billItemId)
    {
        ContractItemId = NotEmpty(contractItemId);
        BillItemId = NotEmpty(billItemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? discount = null)
    {
        Discount = discount ?? Discount;
    }
}
