namespace AlMamoun.Domain.ProfitCenters;

/// <summary>نمط مستند لمركز الربحية. الجدول: SubProfitCenterBill_EN_Type000</summary>
public class ProfitCenterDocumentType : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Type { get; private set; }
    public Guid TypeId { get; private set; }  // TypeGuid

    private ProfitCenterDocumentType() { }

    public ProfitCenterDocumentType(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? type = null, Guid? typeId = null)
    {
        Type = type ?? Type;
        TypeId = typeId ?? TypeId;
    }
}
