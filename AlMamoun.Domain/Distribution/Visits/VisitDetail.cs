namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>تفصيل زيارة. الجدول: DistVd000</summary>
public class VisitDetail : AggregateRoot
{
    public Guid VisitId { get; private set; }  // VistGuid
    public int Type { get; private set; }
    public Guid ObjectId { get; private set; }  // ObjectGuid
    public int Flag { get; private set; }
    public string CustomerNotes { get; private set; } = string.Empty;  // CustNotes
    public string DistributorNotes { get; private set; } = string.Empty;  // DistNotes

    private VisitDetail() { }

    public VisitDetail(Guid visitId, Guid objectId)
    {
        VisitId = NotEmpty(visitId);
        ObjectId = NotEmpty(objectId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, int? flag = null, string? customerNotes = null, string? distributorNotes = null)
    {
        Type = type ?? Type;
        Flag = flag ?? Flag;
        CustomerNotes = Limit(customerNotes, CustomerNotes, 100);
        DistributorNotes = Limit(distributorNotes, DistributorNotes, 100);
    }
}
