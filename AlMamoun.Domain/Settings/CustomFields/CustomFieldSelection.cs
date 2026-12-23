namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>إظهار حقل في نمط. الجدول: CFSelFlds000</summary>
public class CustomFieldSelection : AggregateRoot
{
    public Guid CfId { get; private set; }  // CFGuid
    public Guid BillTypeId { get; private set; }  // BTGuid
    public int Selected { get; private set; }

    private CustomFieldSelection() { }

    public CustomFieldSelection(Guid cfId)
    {
        CfId = NotEmpty(cfId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? billTypeId = null, int? selected = null)
    {
        BillTypeId = billTypeId ?? BillTypeId;
        Selected = selected ?? Selected;
    }
}
