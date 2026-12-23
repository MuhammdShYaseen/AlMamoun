namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>نمط مقابل. الجدول: ContraTypeItems000</summary>
public class ContraTypeItem : AggregateRoot
{
    public Guid TypeId { get; private set; }  // TypeGuid
    public Guid ContraTypeId { get; private set; }  // ContraTypeGuid
    public Guid ContraCustomerId { get; private set; }  // ContraCustGuid
    public Guid ContraStoreId { get; private set; }  // ContraStoreGuid
    public int Type { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid

    private ContraTypeItem() { }

    public ContraTypeItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? typeId = null, Guid? contraTypeId = null, Guid? contraCustomerId = null, Guid? contraStoreId = null,
        int? type = null)
    {
        TypeId = typeId ?? TypeId;
        ContraTypeId = contraTypeId ?? ContraTypeId;
        ContraCustomerId = contraCustomerId ?? ContraCustomerId;
        ContraStoreId = contraStoreId ?? ContraStoreId;
        Type = type ?? Type;
    }
}
