namespace AlMamoun.Domain.Security;

/// <summary>قناع صلاحيات فروع. الجدول: isx000</summary>
public class BranchPermission : AggregateRoot
{
    public Guid ObjectId { get; private set; }  // ObjGuid
    public int Type { get; private set; }
    public long Mask1 { get; private set; }
    public long Mask2 { get; private set; }
    public long Mask3 { get; private set; }
    public long Mask4 { get; private set; }

    private BranchPermission() { }

    public BranchPermission(Guid objectId)
    {
        ObjectId = NotEmpty(objectId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, long? mask1 = null, long? mask2 = null, long? mask3 = null, long? mask4 = null)
    {
        Type = type ?? Type;
        Mask1 = mask1 ?? Mask1;
        Mask2 = mask2 ?? Mask2;
        Mask3 = mask3 ?? Mask3;
        Mask4 = mask4 ?? Mask4;
    }
}
