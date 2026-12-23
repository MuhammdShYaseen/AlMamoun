namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مادة ضمن مجموعة تجميعية. الجدول: gri000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class MaterialGroupItem : AggregateRoot
{
    public Guid GroupId { get; private set; }  // GroupGuid
    public Guid MaterialId { get; private set; }  // MatGuid

    private MaterialGroupItem() { }

    public MaterialGroupItem(Guid groupId, Guid materialId)
    {
        GroupId = NotEmpty(groupId);
        MaterialId = NotEmpty(materialId);
    }
}
