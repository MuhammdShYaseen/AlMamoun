namespace AlMamoun.Domain.Orders;

/// <summary>درجة معيار في تقييم المورد. الجدول: EVSI000</summary>
public class SupplierEvaluationItem : Entity
{
    public Guid EvaluationId { get; private set; }  // EvsGuid
    public Guid CriterionId { get; private set; }  // EvcGuid
    public int Degree { get; private set; }
    public string Remarks { get; private set; } = string.Empty;

    private SupplierEvaluationItem() { }

    public SupplierEvaluationItem(Guid criterionId)
    {
        CriterionId = NotEmpty(criterionId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? degree = null, string? remarks = null)
    {
        Degree = degree ?? Degree;
        Remarks = Limit(remarks, Remarks, 255);
    }

    internal void AttachTo(Guid parentId)
    {
        EvaluationId = parentId;
    }
}
