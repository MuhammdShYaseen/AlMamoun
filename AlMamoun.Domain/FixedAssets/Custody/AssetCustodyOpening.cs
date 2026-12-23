namespace AlMamoun.Domain.FixedAssets.Custody;

/// <summary>عهد أول المدة. الجدول: AssetStartDatePossessions000</summary>
public class AssetCustodyOpening : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public bool IsTransferred { get; private set; }  // IsTransfered

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, int? security = null, bool? isTransferred = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        IsTransferred = isTransferred ?? IsTransferred;
    }
}
