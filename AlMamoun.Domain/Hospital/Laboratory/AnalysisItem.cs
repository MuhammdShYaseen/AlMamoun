namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>بند في تحليل. الجدول: hosAnalysisItems000</summary>
public class AnalysisItem : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Type { get; private set; }  // type
    public string Notes { get; private set; } = string.Empty;
    public string Unit { get; private set; } = string.Empty;
    public Guid LookUpId { get; private set; }  // LookUpGUID
    public string MaxNormalValue { get; private set; } = string.Empty;
    public string MinNormalValue { get; private set; } = string.Empty;

    protected override int NameLength => 100;

    private AnalysisItem() { }

    public AnalysisItem(string code, string name, Guid parentId)
    {
        SetCard(code, name);
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        int? type = null, string? notes = null, string? unit = null, Guid? lookUpId = null,
        string? maxNormalValue = null, string? minNormalValue = null)
    {
        SetCard(code, name, latinName, number, security);
        Type = type ?? Type;
        Notes = Limit(notes, Notes, 250);
        Unit = Limit(unit, Unit, 100);
        LookUpId = lookUpId ?? LookUpId;
        MaxNormalValue = Limit(maxNormalValue, MaxNormalValue, 100);
        MinNormalValue = Limit(minNormalValue, MinNormalValue, 100);
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0507", Messages.AnalysisItemInUse);
}
