namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>مشترك. الجدول: TrnParticipator000</summary>
public class TransferParticipant : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccountGUID
    public string Level { get; private set; } = string.Empty;
    public string Nationality { get; private set; } = string.Empty;  // Nation
    public string Stay { get; private set; } = string.Empty;
    public string CompanyIn { get; private set; } = string.Empty;
    public string CompanyOut { get; private set; } = string.Empty;
    public string OfficeIn { get; private set; } = string.Empty;
    public string OfficeOut { get; private set; } = string.Empty;
    public string Banks { get; private set; } = string.Empty;
    public string OtherCompanyIn { get; private set; } = string.Empty;
    public string OtherCompanyOut { get; private set; } = string.Empty;
    public string ParticipateLevel { get; private set; } = string.Empty;
    public decimal ParticipateRate { get; private set; }
    public decimal ParticipateValue { get; private set; }  // ParticipateVal

    private TransferParticipant() { }

    public TransferParticipant(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, string? name = null, Guid? accountId = null, string? level = null,
        string? nationality = null, string? stay = null, string? companyIn = null, string? companyOut = null,
        string? officeIn = null, string? officeOut = null, string? banks = null, string? otherCompanyIn = null,
        string? otherCompanyOut = null, string? participateLevel = null, decimal? participateRate = null,
        decimal? participateValue = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        Name = NotBlank(name, Name, 250);
        AccountId = accountId ?? AccountId;
        Level = Limit(level, Level, 250);
        Nationality = Limit(nationality, Nationality, 250);
        Stay = Limit(stay, Stay, 250);
        CompanyIn = Limit(companyIn, CompanyIn, 250);
        CompanyOut = Limit(companyOut, CompanyOut, 250);
        OfficeIn = Limit(officeIn, OfficeIn, 250);
        OfficeOut = Limit(officeOut, OfficeOut, 250);
        Banks = Limit(banks, Banks, 250);
        OtherCompanyIn = Limit(otherCompanyIn, OtherCompanyIn, 250);
        OtherCompanyOut = Limit(otherCompanyOut, OtherCompanyOut, 250);
        ParticipateLevel = Limit(participateLevel, ParticipateLevel, 250);
        ParticipateRate = participateRate ?? ParticipateRate;
        ParticipateValue = participateValue ?? ParticipateValue;
    }
}
