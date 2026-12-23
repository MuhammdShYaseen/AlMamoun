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
}
