namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>إظهار حقل إضافي في نمط فاتورة أو سند. الحقل الذي ليس له سجل هنا لا يظهر في النمط. الجدول: CFSelFlds000</summary>
public class CustomFieldSelection : AggregateRoot
{
    public Guid CustomFieldId { get; private set; }  // CFGuid
    public Guid TypeId { get; private set; }  // BTGuid
    public bool IsSelected { get; private set; }  // Selected (int)

    private CustomFieldSelection() { }

    public CustomFieldSelection(Guid customFieldId, Guid typeId)
    {
        CustomFieldId = NotEmpty(customFieldId);
        TypeId = NotEmpty(typeId);
        IsSelected = true;
    }
}
