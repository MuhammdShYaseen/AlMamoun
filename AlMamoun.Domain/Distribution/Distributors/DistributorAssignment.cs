namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>بطاقة مسندة لموزع. الجدول: DistDd000</summary>
public class DistributorAssignment : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid DistributorId { get; private set; }  // DistributorGUID
    public int ObjectType { get; private set; }
    public Guid ObjectId { get; private set; }  // ObjectGUID
    public int ObjectNumber { get; private set; }

    private DistributorAssignment() { }

    public DistributorAssignment(Guid distributorId, Guid objectId)
    {
        DistributorId = NotEmpty(distributorId);
        ObjectId = NotEmpty(objectId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, int? objectType = null, int? objectNumber = null)
    {
        Number = number ?? Number;
        ObjectType = objectType ?? ObjectType;
        ObjectNumber = objectNumber ?? ObjectNumber;
    }
}
