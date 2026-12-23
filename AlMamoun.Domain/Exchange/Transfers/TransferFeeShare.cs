namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>توزيع نسب الأجور. الجدول: TrnRatio000</summary>
public class TransferFeeShare : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public decimal SourceAccountRatio { get; private set; }  // SourceAccRatio
    public decimal DestinationAccountRatio { get; private set; }  // DestAccRatio
    public decimal GeneralAccountRatio { get; private set; }  // GeneralAccRatio
    public long BranchMask { get; private set; }

    private TransferFeeShare() { }

    public TransferFeeShare(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, int? security = null, decimal? sourceAccountRatio = null,
        decimal? destinationAccountRatio = null, decimal? generalAccountRatio = null, long? branchMask = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Security = security ?? Security;
        SourceAccountRatio = sourceAccountRatio ?? SourceAccountRatio;
        DestinationAccountRatio = destinationAccountRatio ?? DestinationAccountRatio;
        GeneralAccountRatio = generalAccountRatio ?? GeneralAccountRatio;
        BranchMask = branchMask ?? BranchMask;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0454", Messages.TransferFeeShareInUse);
}
