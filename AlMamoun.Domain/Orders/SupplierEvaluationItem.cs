namespace AlMamoun.Domain.Orders;

/// <summary>درجة معيار في تقييم المورد. الجدول: EVSI000</summary>
public class SupplierEvaluationItem : Entity
{
    public Guid EvaluationId { get; private set; }  // EvsGuid
    public Guid CriterionId { get; private set; }  // EvcGuid
    public int Degree { get; private set; }
    public string Remarks { get; private set; } = string.Empty;

    private SupplierEvaluationItem() { }

    internal SupplierEvaluationItem(Guid evaluationId, Guid criterionId, int degree, string? remarks)
    {
        EvaluationId = evaluationId;
        CriterionId = NotEmpty(criterionId);
        Degree = degree;
        Remarks = Limit(remarks, Remarks, 255);
    }
}
