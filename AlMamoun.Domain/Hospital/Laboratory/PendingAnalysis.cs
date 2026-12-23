namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>تحليل بانتظار التنفيذ. الجدول: HosToDoAnalysis000</summary>
public class PendingAnalysis : AggregateRoot
{
    public Guid AnalysisId { get; private set; }  // AnalysisGUID
    public Guid AnalysisOrderId { get; private set; }  // AnalysisOrderGUID

    private PendingAnalysis() { }

    public PendingAnalysis(Guid analysisId, Guid analysisOrderId)
    {
        AnalysisId = NotEmpty(analysisId);
        AnalysisOrderId = NotEmpty(analysisOrderId);
    }
}
