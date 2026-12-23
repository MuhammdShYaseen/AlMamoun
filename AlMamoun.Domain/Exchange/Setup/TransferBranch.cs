namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>فرع حوالات. الجدول: TrnBranch000</summary>
public class TransferBranch : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AmeenBranchId { get; private set; }  // MamBranchGUID
    public Guid BranchAccountId { get; private set; }  // BranchAccGUID
    public Guid CashAccountId { get; private set; }  // CashAccGUID
    public Guid TotalWagesAccountId { get; private set; }  // TotalWagesAccGUID
    public Guid WagesAccountId { get; private set; }  // WagesAccGUID
    public Guid BranchStoreId { get; private set; }  // BranchStoreGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string BranchChief { get; private set; } = string.Empty;
    public Guid BranchChiefAccountId { get; private set; }  // BranchChiefAccGUID
    public string Company { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Phone1 { get; private set; } = string.Empty;  // Phon1
    public string Phone2 { get; private set; } = string.Empty;  // Phon2
    public string Fax { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail
    public long BranchMask { get; private set; }
    public Guid DiscountAccount { get; private set; }  // DiscountAcc
    public Guid ExtraAccount { get; private set; }  // ExtraAcc
    public Guid ReturnAccount { get; private set; }  // ReturnAcc
    public Guid CostCenterId { get; private set; }  // CostGuid

    private TransferBranch() { }

    public TransferBranch(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, Guid? ameenBranchId = null, Guid? branchAccountId = null, Guid? cashAccountId = null,
        Guid? totalWagesAccountId = null, Guid? wagesAccountId = null, Guid? branchStoreId = null,
        Guid? currencyId = null, decimal? currencyRate = null, string? branchChief = null,
        Guid? branchChiefAccountId = null, string? company = null, string? state = null, string? city = null,
        string? address = null, string? phone1 = null, string? phone2 = null, string? fax = null,
        string? email = null, long? branchMask = null, Guid? discountAccount = null, Guid? extraAccount = null,
        Guid? returnAccount = null, Guid? costCenterId = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        AmeenBranchId = ameenBranchId ?? AmeenBranchId;
        BranchAccountId = branchAccountId ?? BranchAccountId;
        CashAccountId = cashAccountId ?? CashAccountId;
        TotalWagesAccountId = totalWagesAccountId ?? TotalWagesAccountId;
        WagesAccountId = wagesAccountId ?? WagesAccountId;
        BranchStoreId = branchStoreId ?? BranchStoreId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        BranchChief = Limit(branchChief, BranchChief, 250);
        BranchChiefAccountId = branchChiefAccountId ?? BranchChiefAccountId;
        Company = Limit(company, Company, 250);
        State = Limit(state, State, 250);
        City = Limit(city, City, 250);
        Address = Limit(address, Address, 250);
        Phone1 = Limit(phone1, Phone1, 250);
        Phone2 = Limit(phone2, Phone2, 250);
        Fax = Limit(fax, Fax, 250);
        Email = Limit(email, Email, 250);
        BranchMask = branchMask ?? BranchMask;
        DiscountAccount = discountAccount ?? DiscountAccount;
        ExtraAccount = extraAccount ?? ExtraAccount;
        ReturnAccount = returnAccount ?? ReturnAccount;
        CostCenterId = costCenterId ?? CostCenterId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0456", Messages.TransferBranchInUse);
}
