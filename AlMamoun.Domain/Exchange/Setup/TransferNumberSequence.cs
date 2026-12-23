namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>آخر رقم حوالة بين فرعين. الجدول: TrnGenerator000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class TransferNumberSequence : AggregateRoot
{
    public int Type { get; private set; }
    public string LastNumber { get; private set; } = string.Empty;  // Number
    public Guid SourceBranchId { get; private set; }  // SourceBranchGUID
    public Guid DestinationBranchId { get; private set; }  // DestBranchGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, string? lastNumber = null, Guid? sourceBranchId = null, Guid? destinationBranchId = null)
    {
        Type = type ?? Type;
        LastNumber = Limit(lastNumber, LastNumber, 100);
        SourceBranchId = sourceBranchId ?? SourceBranchId;
        DestinationBranchId = destinationBranchId ?? DestinationBranchId;
    }
}
