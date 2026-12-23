namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>مادة ضمن الغرفة. الجدول: hosSiteDetail000</summary>
public class RoomMaterial : AggregateRoot
{
    public decimal Cost { get; private set; }
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid ParentId { get; private set; }  // ParentGUID

    private RoomMaterial() { }

    public RoomMaterial(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? cost = null, Guid? materialId = null)
    {
        Cost = cost ?? Cost;
        MaterialId = materialId ?? MaterialId;
    }
}
