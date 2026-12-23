namespace AlMamoun.Domain.Hospital.Care;

/// <summary>خدمة طبية. الجدول: hosGeneralOperation000</summary>
public class MedicalService : CardEntity
{
    public decimal Cost { get; private set; }
    public int Type { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccGuid
    public decimal WorkerFee { get; private set; }

    protected override int NameLength => 100;

    private MedicalService() { }

    public MedicalService(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        decimal? cost = null, int? type = null, string? notes = null, Guid? accountId = null,
        decimal? workerFee = null)
    {
        SetCard(code, name, latinName, number, security);
        Cost = cost ?? Cost;
        Type = type ?? Type;
        Notes = Limit(notes, Notes, 250);
        AccountId = accountId ?? AccountId;
        WorkerFee = workerFee ?? WorkerFee;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0500", Messages.MedicalServiceInUse);
}
