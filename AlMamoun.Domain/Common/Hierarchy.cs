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

    /// <summary>البطاقات المطلوبة وكل ما تحتها، دون تكرار، مع مستوى كل منها. المصدر: fnGetAccountsList و fnGetStoresListByLevel.</summary>
    /// <param name="childrenOf">ما تحت البطاقة مباشرة: أبناؤها في الشجرة، أو فروعها إذا كانت تجميعية، أو كلاهما.</param>
    public static List<(Guid Id, int Level)> Expand(IEnumerable<Guid> roots, Func<Guid, IEnumerable<Guid>> childrenOf)
    {
        var result = new List<(Guid Id, int Level)>();
        var visited = new HashSet<Guid>();
        Add(roots, 0);
        for (var i = 0; i < result.Count; i++)
            Add(childrenOf(result[i].Id), result[i].Level + 1);
        return result;

        void Add(IEnumerable<Guid> ids, int level) =>
            result.AddRange(ids.Where(visited.Add).Select(id => (id, level)));
    }

    /// <summary>البطاقة وكل ما فوقها.</summary>
    /// <param name="parentOf">يعيد أب البطاقة، أو Guid.Empty للجذر، أو null إذا لم تكن البطاقة موجودة.</param>
    public static HashSet<Guid> WithParents(Guid id, Func<Guid, Guid?> parentOf)
    {
        var result = new HashSet<Guid>();
        for (var current = id; current != Guid.Empty && result.Add(current); current = parentOf(current) ?? Guid.Empty) { }
        return result;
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
