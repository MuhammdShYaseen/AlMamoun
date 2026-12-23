namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>قيم طبيعية حسب العمر والجنس. الجدول: HosAnaDet000</summary>
public class AnalysisNormalRange : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Gender { get; private set; }
    public decimal FromAge { get; private set; }
    public decimal ToAge { get; private set; }
    public string OtherCondition { get; private set; } = string.Empty;  // OtherCond
    public string NormalFrom { get; private set; } = string.Empty;
    public string NormalTo { get; private set; } = string.Empty;
    public string Unit { get; private set; } = string.Empty;

    private AnalysisNormalRange() { }

    public AnalysisNormalRange(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? gender = null, decimal? fromAge = null, decimal? toAge = null, string? otherCondition = null,
        string? normalFrom = null, string? normalTo = null, string? unit = null)
    {
        Gender = gender ?? Gender;
        FromAge = fromAge ?? FromAge;
        ToAge = toAge ?? ToAge;
        OtherCondition = Limit(otherCondition, OtherCondition, 100);
        NormalFrom = Limit(normalFrom, NormalFrom, 100);
        NormalTo = Limit(normalTo, NormalTo, 100);
        Unit = Limit(unit, Unit, 100);
    }
}
