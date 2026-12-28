using System.Globalization;

namespace AlMamoun.Domain.Orders;

/// <summary>اختبار في تقييم العينة. الجدول: EVMI000</summary>
public class MaterialEvaluationTest : Entity
{
    public Guid EvaluationId { get; private set; }  // EvmGuid
    public string SampleNumber { get; private set; } = string.Empty;
    public string TestType { get; private set; } = string.Empty;
    public string TestResult { get; private set; } = string.Empty;
    /// <summary>هل قُبلت العينة، كما كتبه من اختبرها.</summary>
    public string AcceptedState { get; private set; } = string.Empty;
    public string Remarks { get; private set; } = string.Empty;

    private MaterialEvaluationTest() { }

    internal MaterialEvaluationTest(Guid evaluationId, string? sampleNumber, string testType, string? result, string? state, string? remarks)
    {
        EvaluationId = evaluationId;
        SampleNumber = Limit(sampleNumber, SampleNumber, 255);
        TestType = NotBlank(testType, TestType, 255);
        TestResult = Limit(result, TestResult, 255);
        AcceptedState = Limit(state, AcceptedState, 255);
        Remarks = Limit(remarks, Remarks, 255);
    }

    /// <summary>النتيجتان تُقارنان كرقمين إذا كانتا رقمين، وإلا كنصين. الأصل يقارنهما كنصين دائماً، فتصير 9 أكبر من 10.</summary>
    public bool ResultIs(ConditionOperator @operator, string value)
    {
        var order = decimal.TryParse(TestResult, NumberStyles.Number, CultureInfo.InvariantCulture, out var own)
            && decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var other)
                ? own.CompareTo(other) : string.Compare(TestResult, value, StringComparison.OrdinalIgnoreCase);
        return @operator switch
        {
            ConditionOperator.Contains => TestResult.Contains(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperator.NotContains => !TestResult.Contains(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperator.StartsWith => TestResult.StartsWith(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperator.NotStartsWith => !TestResult.StartsWith(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperator.EndsWith => TestResult.EndsWith(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperator.NotEndsWith => !TestResult.EndsWith(value, StringComparison.OrdinalIgnoreCase),
            ConditionOperator.NotEqual => order != 0,
            ConditionOperator.Greater => order > 0,
            ConditionOperator.GreaterOrEqual => order >= 0,
            ConditionOperator.Less => order < 0,
            ConditionOperator.LessOrEqual => order <= 0,
            _ => order == 0
        };
    }
}
