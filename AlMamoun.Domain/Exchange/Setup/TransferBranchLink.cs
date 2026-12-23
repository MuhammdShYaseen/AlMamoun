namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>إعداد بين فرعين. الجدول: TrnBranchsConfig000</summary>
public class TransferBranchLink : AggregateRoot
{
    public int Number { get; private set; }
    public Guid SourceId { get; private set; }  // SourceGUID
    public Guid DestinationId { get; private set; }  // DestinationGUID
    public Guid WagesTypeId { get; private set; }  // WagesTypeGUID
    public Guid RatioTypeId { get; private set; }  // RatioTypeGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid WagesAccountId { get; private set; }  // WagesAccountGUID

    private TransferBranchLink() { }

    public TransferBranchLink(Guid sourceId, Guid destinationId)
    {
        SourceId = NotEmpty(sourceId);
        DestinationId = NotEmpty(destinationId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? wagesTypeId = null, Guid? ratioTypeId = null, Guid? accountId = null,
        Guid? wagesAccountId = null)
    {
        Number = number ?? Number;
        WagesTypeId = wagesTypeId ?? WagesTypeId;
        RatioTypeId = ratioTypeId ?? RatioTypeId;
        AccountId = accountId ?? AccountId;
        WagesAccountId = wagesAccountId ?? WagesAccountId;
    }
}
