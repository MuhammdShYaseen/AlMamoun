namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>بطاقة أجور حوالات. الجدول: TrnWages000</summary>
public class TransferFee : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public bool UseRange { get; private set; }
    public bool UsePercent { get; private set; }
    public decimal LowWages { get; private set; }
    public decimal Ratio { get; private set; }
    public int RatioType { get; private set; }
    public int Security { get; private set; }
    public int Type { get; private set; }
    public long BranchMask { get; private set; }

    private TransferFee() { }

    public TransferFee(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, Guid? currencyId = null, decimal? currencyRate = null,
        bool? useRange = null, bool? usePercent = null, decimal? lowWages = null, decimal? ratio = null,
        int? ratioType = null, int? security = null, int? type = null, long? branchMask = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 100);
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        UseRange = useRange ?? UseRange;
        UsePercent = usePercent ?? UsePercent;
        LowWages = lowWages ?? LowWages;
        Ratio = ratio ?? Ratio;
        RatioType = ratioType ?? RatioType;
        Security = security ?? Security;
        Type = type ?? Type;
        BranchMask = branchMask ?? BranchMask;
    }

    private readonly List<TransferFeeRange> _ranges = [];

    public IReadOnlyList<TransferFeeRange> Ranges => _ranges;

    public void AddRange(TransferFeeRange range)
    {
        range.AttachTo(Id, _ranges.Count == 0 ? 1 : _ranges.Max(x => x.Number) + 1);
        _ranges.Add(range);
    }

    public void RemoveRange(Guid id) => _ranges.RemoveAll(x => x.Id == id);

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0451", Messages.TransferFeeInUse);
}
