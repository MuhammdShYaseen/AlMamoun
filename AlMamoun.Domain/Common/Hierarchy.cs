namespace AlMamoun.Domain.Common;

/// <summary>قاعدة الشجرات المشتركة: الحسابات، ومراكز الكلفة، والمستودعات، والمجموعات، والفروع.</summary>
public static class Hierarchy
{
    /// <summary>يتأكد من أن الأب الجديد موجود، وأنه ليس البطاقة نفسها ولا واحداً من أبنائها.</summary>
    /// <param name="parentOf">يعيد أب البطاقة، أو Guid.Empty للجذر، أو null إذا لم تكن البطاقة موجودة.</param>
    public static void EnsureValidParent(
        Guid id, Guid newParentId, Func<Guid, Guid?> parentOf, string orphanCode, string cycleCode)
    {
        var visited = new HashSet<Guid>();
        var current = newParentId;

        while (current != Guid.Empty)
        {
            if (current == id || !visited.Add(current))
                throw new DomainException(cycleCode, Messages.CardMovedUnderItself);

            current = parentOf(current)
                ?? throw new DomainException(orphanCode, Messages.ParentCardNotFound);
        }
    }

    /// <summary>يجمع كل مبلغ على بطاقته وعلى كل آبائها. المصدر: prcEntry_post.</summary>
    /// <param name="parentOf">يعيد أب البطاقة، أو Guid.Empty للجذر، أو null إذا لم تكن البطاقة موجودة.</param>
    public static Dictionary<Guid, (decimal Debit, decimal Credit)> SumWithParents(
        IEnumerable<(Guid Id, decimal Debit, decimal Credit)> amounts, Func<Guid, Guid?> parentOf)
    {
        var totals = new Dictionary<Guid, (decimal Debit, decimal Credit)>();
        foreach (var (id, debit, credit) in amounts)
        {
            var visited = new HashSet<Guid>();
            for (var current = id; current != Guid.Empty && visited.Add(current); current = parentOf(current) ?? Guid.Empty)
            {
                var sum = totals.GetValueOrDefault(current);
                totals[current] = (sum.Debit + debit, sum.Credit + credit);
            }
        }
        return totals;
    }
}
