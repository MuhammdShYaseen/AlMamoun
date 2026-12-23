namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>مادة مطلوبة. الجدول: DistReqMatsDetails000</summary>
public class RequiredMaterialItem : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid MaterialId { get; private set; }  // MaterialGuid
    public int Quantity { get; private set; }
    public int Unit { get; private set; }  // Unity
    public int Type { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialId = null, int? quantity = null, int? unit = null, int? type = null)
    {
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Type = type ?? Type;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
