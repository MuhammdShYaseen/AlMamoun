namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>مركز صرافة. الجدول: TrnCenter000</summary>
public class ExchangeCenter : CardEntity
{
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid AccountId { get; private set; }  // AccountGuid
    public Guid BranchId { get; private set; }  // BranchGuid
    public Guid CompanyId { get; private set; }  // CompanyGuid
    public string Notes { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Fax { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail
    public string Address { get; private set; } = string.Empty;
    public Guid ManagementCurrencyAccountId { get; private set; }  // ManagementCurrencyAccountGuid
    public Guid CenterCurrencyAccountId { get; private set; }  // CurrencyAccountGuidCenter

    private ExchangeCenter() { }

    public ExchangeCenter(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? costCenterId = null, Guid? accountId = null, Guid? branchId = null, Guid? companyId = null,
        string? notes = null, string? phone = null, string? fax = null, string? email = null, string? address = null,
        Guid? managementCurrencyAccountId = null, Guid? centerCurrencyAccountId = null)
    {
        SetCard(code, name, latinName, number, security);
        CostCenterId = costCenterId ?? CostCenterId;
        AccountId = accountId ?? AccountId;
        BranchId = branchId ?? BranchId;
        CompanyId = companyId ?? CompanyId;
        Notes = Limit(notes, Notes, 250);
        Phone = Limit(phone, Phone, 250);
        Fax = Limit(fax, Fax, 250);
        Email = Limit(email, Email, 250);
        Address = Limit(address, Address, 250);
        ManagementCurrencyAccountId = managementCurrencyAccountId ?? ManagementCurrencyAccountId;
        CenterCurrencyAccountId = centerCurrencyAccountId ?? CenterCurrencyAccountId;
    }
}
