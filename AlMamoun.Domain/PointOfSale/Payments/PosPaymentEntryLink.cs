namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>ربط الدفعة بالقيد. الجدول: POSPaymentLink000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class PosPaymentEntryLink : AggregateRoot
{
    public Guid EntryId { get; private set; }  // EntryGuid
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Type { get; private set; }

    private PosPaymentEntryLink() { }

    public PosPaymentEntryLink(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? entryId = null, int? type = null)
    {
        EntryId = entryId ?? EntryId;
        Type = type ?? Type;
    }
}
