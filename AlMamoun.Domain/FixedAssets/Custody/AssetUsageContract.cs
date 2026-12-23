namespace AlMamoun.Domain.FixedAssets.Custody;

/// <summary>عقد استثمار أصل. الجدول: AssetUtilizeContract000</summary>
public class AssetUsageContract : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public Guid Customer { get; private set; }
    public Guid Asset { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public DateTime CloseDate { get; private set; } = NoDate;
    public bool IsCloseDateActive { get; private set; }
    public Guid SourceStore { get; private set; }
    public Guid DestinationStore { get; private set; }
    public Guid Branch { get; private set; }
    public Guid OutBillType { get; private set; }
    public Guid InBillType { get; private set; }
    public Guid OutBillId { get; private set; }  // OutBillGuid
    public Guid InBillId { get; private set; }  // InBillGuid
    public Guid ClosureOutBillId { get; private set; }  // ClosureOutBillGuid
    public Guid ClosureInBillId { get; private set; }  // ClosureInBillGuid
    public string Notes { get; private set; } = string.Empty;

    private AssetUsageContract() { }

    public AssetUsageContract(Guid customer, Guid asset)
    {
        Customer = NotEmpty(customer);
        Asset = NotEmpty(asset);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, string? code = null, DateTime? date = null,
        DateTime? closeDate = null, bool? isCloseDateActive = null, Guid? sourceStore = null,
        Guid? destinationStore = null, Guid? branch = null, Guid? outBillType = null, Guid? inBillType = null,
        Guid? outBillId = null, Guid? inBillId = null, Guid? closureOutBillId = null, Guid? closureInBillId = null,
        string? notes = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        Code = Limit(code, Code, 100);
        Date = date ?? Date;
        CloseDate = closeDate ?? CloseDate;
        IsCloseDateActive = isCloseDateActive ?? IsCloseDateActive;
        SourceStore = sourceStore ?? SourceStore;
        DestinationStore = destinationStore ?? DestinationStore;
        Branch = branch ?? Branch;
        OutBillType = outBillType ?? OutBillType;
        InBillType = inBillType ?? InBillType;
        OutBillId = outBillId ?? OutBillId;
        InBillId = inBillId ?? InBillId;
        ClosureOutBillId = closureOutBillId ?? ClosureOutBillId;
        ClosureInBillId = closureInBillId ?? ClosureInBillId;
        Notes = Limit(notes, Notes, 250);
    }
}
