namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>شركة حوالات. الجدول: TrnCompany000</summary>
public class TransferCompany : CardEntity
{
    public string Notes { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Fax { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail

    private TransferCompany() { }

    public TransferCompany(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, string? phone = null, string? fax = null, string? email = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        Phone = Limit(phone, Phone, 250);
        Fax = Limit(fax, Fax, 250);
        Email = Limit(email, Email, 250);
    }
}
