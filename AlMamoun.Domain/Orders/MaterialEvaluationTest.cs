namespace AlMamoun.Domain.Orders;

/// <summary>اختبار في تقييم العينة. الجدول: EVMI000</summary>
public class MaterialEvaluationTest : Entity
{
    public Guid EvaluationId { get; private set; }  // EvmGuid
    public string SampleNumber { get; private set; } = string.Empty;
    public string TestType { get; private set; } = string.Empty;
    public string TestResult { get; private set; } = string.Empty;
    public string AcceptedState { get; private set; } = string.Empty;
    public string Remarks { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? sampleNumber = null, string? testType = null, string? testResult = null, string? acceptedState = null,
        string? remarks = null)
    {
        SampleNumber = Limit(sampleNumber, SampleNumber, 255);
        TestType = Limit(testType, TestType, 255);
        TestResult = Limit(testResult, TestResult, 255);
        AcceptedState = Limit(acceptedState, AcceptedState, 255);
        Remarks = Limit(remarks, Remarks, 255);
    }

    internal void AttachTo(Guid parentId)
    {
        EvaluationId = parentId;
    }
}
