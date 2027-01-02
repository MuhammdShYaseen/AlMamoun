namespace AlMamoun.Client;

/// <summary>السيرفر الذي يتصل به البرنامج.</summary>
public sealed class ClientOptions
{
    /// <summary>مثل https://server:5271. ‏http لا يُقبل إلا على جهاز السيرفر نفسه.</summary>
    public required Uri Address { get; init; }

    /// <summary>
    /// بصمة شهادة السيرفر (SHA-256) كما يعرضها Install-Service.ps1، فيُوثق بها دون تثبيتها في ويندوز.
    /// فارغة: يُوثق بما يثق به ويندوز.
    /// </summary>
    public string? CertificateFingerprint { get; init; }

    /// <summary>أطول انتظار لبداية الرد. الاستعادة وإعادة الحساب على ملف كبير تأخذ دقائق.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(30);
}
