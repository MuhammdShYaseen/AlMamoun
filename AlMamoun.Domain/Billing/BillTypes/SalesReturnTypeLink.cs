namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>ربط نمط المبيع بنمط مرتجعه. الجدول: gbt000</summary>
public class SalesReturnTypeLink : AggregateRoot
{
    public int Number { get; private set; }
    public Guid SalesBillType { get; private set; }
    public Guid RSalesBillType { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID

    private SalesReturnTypeLink() { }

    public SalesReturnTypeLink(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? salesBillType = null, Guid? rSalesBillType = null)
    {
        Number = number ?? Number;
        SalesBillType = salesBillType ?? SalesBillType;
        RSalesBillType = rSalesBillType ?? RSalesBillType;
    }
}
