namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>شركة تالمأمون. الجدول: hosInsuranceCard000</summary>
public class InsuranceCompany : CardEntity
{
    public string Address { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccGuid

    private InsuranceCompany() { }

    public InsuranceCompany(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? address = null, string? phone = null, Guid? accountId = null)
    {
        SetCard(code, name, latinName, number, security);
        Address = Limit(address, Address, 250);
        Phone = Limit(phone, Phone, 250);
        AccountId = accountId ?? AccountId;
    }
}
