namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>مكتب حوالات. الجدول: TrnOffice000</summary>
public class TransferOffice : CardEntity
{
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid WagesAccountId { get; private set; }  // WagesAccGUID
    public string Company { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Phone1 { get; private set; } = string.Empty;  // Phon1
    public string Phone2 { get; private set; } = string.Empty;  // Phon2
    public string Fax { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail
    public long BranchMask { get; private set; }
    public bool Local { get; private set; }  // bLocal
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal

    private TransferOffice() { }

    public TransferOffice(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? accountId = null, Guid? wagesAccountId = null, string? company = null, string? city = null,
        string? state = null, string? phone1 = null, string? phone2 = null, string? fax = null, string? email = null,
        long? branchMask = null, bool? local = null, Guid? costCenterId = null, Guid? currencyId = null,
        decimal? currencyRate = null)
    {
        SetCard(code, name, latinName, number, security);
        AccountId = accountId ?? AccountId;
        WagesAccountId = wagesAccountId ?? WagesAccountId;
        Company = Limit(company, Company, 250);
        City = Limit(city, City, 250);
        State = Limit(state, State, 250);
        Phone1 = Limit(phone1, Phone1, 250);
        Phone2 = Limit(phone2, Phone2, 250);
        Fax = Limit(fax, Fax, 250);
        Email = Limit(email, Email, 250);
        BranchMask = branchMask ?? BranchMask;
        Local = local ?? Local;
        CostCenterId = costCenterId ?? CostCenterId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }
}
