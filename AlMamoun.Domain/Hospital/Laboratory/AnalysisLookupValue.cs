namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>قيمة جاهزة لنتيجة. الجدول: HosAnalysisLookUpValues000</summary>
public class AnalysisLookupValue : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Value { get; private set; } = string.Empty;

    private AnalysisLookupValue() { }

    public AnalysisLookupValue(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? value = null)
    {
        Value = Limit(value, Value, 100);
    }
}
