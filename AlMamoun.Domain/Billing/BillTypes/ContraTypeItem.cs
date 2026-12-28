namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>نمط في ملف مرتبط، والنمط الذي يقابله في هذا الملف. الجدول: ContraTypeItems000</summary>
public class ContraTypeItem : AggregateRoot
{
    /// <summary>النمط في الملف المرتبط.</summary>
    public Guid TypeId { get; private set; }  // TypeGuid
    /// <summary>النمط في هذا الملف.</summary>
    public Guid ContraTypeId { get; private set; }  // ContraTypeGuid
    public Guid ContraCustomerId { get; private set; }  // ContraCustGuid
    public Guid ContraStoreId { get; private set; }  // ContraStoreGuid
    public LinkedTypeKind Type { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid

    private ContraTypeItem() { }

    public ContraTypeItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? typeId = null, Guid? contraTypeId = null, Guid? contraCustomerId = null, Guid? contraStoreId = null,
        LinkedTypeKind? type = null)
    {
        TypeId = typeId ?? TypeId;
        ContraTypeId = contraTypeId ?? ContraTypeId;
        ContraCustomerId = contraCustomerId ?? ContraCustomerId;
        ContraStoreId = contraStoreId ?? ContraStoreId;
        Type = type ?? Type;
    }
}
