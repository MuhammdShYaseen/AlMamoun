namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>تحليل في الطلب. الجدول: hosAnalysisOrderDetail000</summary>
public class AnalysisOrderItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid AnalysisId { get; private set; }  // AnalysisGUID
    public string Notes { get; private set; } = string.Empty;
    public string Result { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MainAnalysis { get; private set; }
    public string State { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? analysisId = null, string? notes = null, string? result = null, Guid? mainAnalysis = null,
        string? state = null)
    {
        AnalysisId = analysisId ?? AnalysisId;
        Notes = Limit(notes, Notes, 250);
        Result = Limit(result, Result, 100);
        MainAnalysis = mainAnalysis ?? MainAnalysis;
        State = Limit(state, State, 100);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
