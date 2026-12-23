namespace AlMamoun.Domain.Manufacturing.JobOrders;

/// <summary>مادة في مناقلة أمر التشغيل. الجدول: JocTransItems000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class JobOrderTransferItem : AggregateRoot
{
    public Guid TransId { get; private set; }  // TransGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public decimal Quantity { get; private set; }  // Qty

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? transId = null, Guid? materialId = null, decimal? quantity = null)
    {
        TransId = transId ?? TransId;
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
    }
}
