namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>مستودع ضمن مستودع تجميعي. الجدول: sti000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class StoreItem : AggregateRoot
{
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid ParentId { get; private set; }  // ParentGuid

    private StoreItem() { }

    public StoreItem(Guid storeId, Guid parentId)
    {
        StoreId = NotEmpty(storeId);
        ParentId = NotEmpty(parentId);
    }
}
