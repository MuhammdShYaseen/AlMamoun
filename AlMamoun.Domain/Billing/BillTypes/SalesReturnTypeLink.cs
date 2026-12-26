namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>ربط نمط المبيع بنمط مرتجعه، ليُولّد المرتجع من فاتورة البيع. الجدول: gbt000</summary>
public class SalesReturnTypeLink : AggregateRoot
{
    public int Number { get; private set; }
    public Guid SalesTypeId { get; private set; }  // SalesBillType
    public Guid ReturnTypeId { get; private set; }  // RSalesBillType

    /// <summary>لا يقرؤه أي إجراء في القاعدة الأصلية. فارغ في الروابط الجديدة.</summary>
    public Guid ParentId { get; private set; }  // ParentID

    private SalesReturnTypeLink() { }

    public SalesReturnTypeLink(BillType salesType, BillType returnType, int number)
    {
        SalesTypeId = salesType.Id;
        Number = number;
        ChangeReturnType(salesType, returnType);
    }

    public void ChangeReturnType(BillType salesType, BillType returnType)
    {
        Ensure(salesType is { Kind: BillKind.Sale, Group: BillTypeGroup.Standard }
            && returnType is { Kind: BillKind.SaleReturn, Group: BillTypeGroup.Standard },
            "SalesReturnType", Messages.SalesReturnTypeInvalid, salesType.Name, returnType.Name);
        ReturnTypeId = returnType.Id;
    }
}
