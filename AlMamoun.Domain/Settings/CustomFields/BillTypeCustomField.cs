namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>حقل إضافي في نمط فاتورة. لا يستعمله أي إجراء، والمستعمل هو CustomFieldSelection. الجدول: BTCF000</summary>
public class BillTypeCustomField : AggregateRoot
{
    public Guid BillTypeId { get; private set; }  // BTGuid
    public Guid CustomFieldId { get; private set; }  // CFGuid
    public bool Visible { get; private set; }

    private BillTypeCustomField() { }

    public BillTypeCustomField(Guid billTypeId, Guid customFieldId)
    {
        BillTypeId = NotEmpty(billTypeId);
        CustomFieldId = NotEmpty(customFieldId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(bool? visible = null)
    {
        Visible = visible ?? Visible;
    }
}
