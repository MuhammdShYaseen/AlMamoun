namespace AlMamoun.Domain.Billing.Bills;

/// <summary>ربط فاتورتين. الجدول: BillRelations000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class BillRelation : AggregateRoot
{
    public Guid BillId { get; private set; }  // BillGuid
    public Guid RelatedBillId { get; private set; }  // RelatedBillGuid

    private BillRelation() { }

    /// <param name="areRelated">هل يوجد ربط سابق بين الفاتورتين بأي اتجاه؟</param>
    public BillRelation(Guid billId, Guid relatedBillId, Func<Guid, Guid, bool> areRelated)
    {
        Ensure(billId != relatedBillId, "MamE0001", Messages.BillRelatedToItself);
        Ensure(!areRelated(relatedBillId, billId), "MamE0001", Messages.BillsAlreadyRelated);
        BillId = billId;
        RelatedBillId = relatedBillId;
    }
}
