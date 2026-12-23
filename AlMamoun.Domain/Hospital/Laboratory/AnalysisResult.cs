namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>نتيجة بند تحليل. الجدول: HosAnalysisResults000</summary>
public class AnalysisResult : AggregateRoot
{
    public Guid AnalysisOrderId { get; private set; }  // AnalysisOrderGuid
    public Guid ItemId { get; private set; }  // ItemGUID
    public string Result { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;

    private AnalysisResult() { }

    public AnalysisResult(Guid analysisOrderId, Guid itemId)
    {
        AnalysisOrderId = NotEmpty(analysisOrderId);
        ItemId = NotEmpty(itemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? result = null, string? notes = null)
    {
        Result = Limit(result, Result, 100);
        Notes = Limit(notes, Notes, 250);
    }
}
