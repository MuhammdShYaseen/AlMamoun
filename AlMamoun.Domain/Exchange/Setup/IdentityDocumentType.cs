namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>نوع وثيقة هوية. الجدول: TrDocType000</summary>
public class IdentityDocumentType : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    private IdentityDocumentType() { }

    public IdentityDocumentType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null)
    {
        Name = NotBlank(name, Name, 250);
    }
}
