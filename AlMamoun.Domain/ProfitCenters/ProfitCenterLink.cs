namespace AlMamoun.Domain.ProfitCenters;

/// <summary>مركز ربحية معرّف للارتباط. الجدول: PFCCentersList000</summary>
public class ProfitCenterLink : AggregateRoot
{
    public Guid CenterId { get; private set; }  // CenterGuid
    public string Name { get; private set; } = string.Empty;

    private ProfitCenterLink() { }

    public ProfitCenterLink(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? centerId = null, string? name = null)
    {
        CenterId = centerId ?? CenterId;
        Name = NotBlank(name, Name, 250);
    }
}
