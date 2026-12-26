namespace AlMamoun.Domain.Inventory.SerialNumbers;

/// <summary>حركة رقم تسلسلي في فاتورة. الجدول: snt000</summary>
public class SerialNumberMovement : Entity
{
    public int Item { get; private set; }  // Item (float)
    public Guid BillItemId { get; private set; }  // biGUID
    public Guid StoreId { get; private set; }  // stGUID
    public Guid SerialNumberId { get; private set; }  // ParentGUID
    public string Notes { get; private set; } = string.Empty;
    public Guid BillId { get; private set; }  // buGuid

    private SerialNumberMovement() { }

    public SerialNumberMovement(
        int? item = null, Guid? billItemId = null, Guid? storeId = null, string? notes = null, Guid? billId = null)
    {
        Item = item ?? Item;
        BillItemId = billItemId ?? BillItemId;
        StoreId = storeId ?? StoreId;
        Notes = Limit(notes, Notes, 250);
        BillId = billId ?? BillId;
    }

    /// <returns>هل كان الربط مختلفاً؟</returns>
    internal bool LinkTo(Guid billId, Guid storeId)
    {
        if (BillId == billId && StoreId == storeId)
            return false;
        BillId = billId;
        StoreId = storeId;
        return true;
    }

    internal void AttachTo(Guid parentId)
    {
        SerialNumberId = parentId;
    }
}
