namespace AlMamoun.Domain.Accounting.CostCenters;

/// <summary>نقل مركز الكلفة في الشجرة مع أرصدته، كما في AccountTree.</summary>
/// <param name="findCostCenter">يعيد المركز أو null. يجب أن يعيد الكائن نفسه عند تكرار المعرّف.</param>
public sealed class CostCenterTree(Func<Guid, CostCenter?> findCostCenter)
{
    public void Move(CostCenter center, Guid newParentId)
    {
        if (newParentId == center.ParentId)
            return;

        var oldParentId = center.ParentId;
        center.MoveTo(newParentId, id => findCostCenter(id)?.ParentId);
        Add(oldParentId, -center.Debit, -center.Credit);
        Add(newParentId, center.Debit, center.Credit);
    }

    private void Add(Guid id, decimal debit, decimal credit)
    {
        for (var parent = Find(id); parent is not null; parent = Find(parent.ParentId))
            parent.ApplyPosting(debit, credit);
    }

    private CostCenter? Find(Guid id) => id == Guid.Empty ? null : findCostCenter(id);
}
