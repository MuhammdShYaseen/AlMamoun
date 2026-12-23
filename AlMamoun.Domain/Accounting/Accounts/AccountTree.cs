namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>
/// نقل الحساب في الشجرة مع أرصدته: رصيد الأب هو مجموع أبنائه، فيُخصم من الآباء القدامى ويضاف إلى الجدد.
/// </summary>
/// <param name="findAccount">يعيد الحساب أو null. يجب أن يعيد الكائن نفسه عند تكرار المعرّف.</param>
public sealed class AccountTree(Func<Guid, Account?> findAccount)
{
    /// <param name="newParentHasMovements">هل على الأب الجديد أسطر قيود؟</param>
    public void Move(Account account, Guid newParentId, bool newParentHasMovements)
    {
        if (newParentId == account.ParentId)
            return;

        var oldParentId = account.ParentId;
        account.MoveTo(newParentId, id => findAccount(id)?.ParentId, newParentHasMovements);
        Add(oldParentId, -account.Debit, -account.Credit);
        Add(newParentId, account.Debit, account.Credit);
        ChangeChildren(oldParentId, -1);
        ChangeChildren(newParentId, 1);
    }

    private void Add(Guid id, decimal debit, decimal credit)
    {
        for (var parent = Find(id); parent is not null; parent = Find(parent.ParentId))
            parent.ApplyPosting(debit, credit);
    }

    private void ChangeChildren(Guid id, int change)
    {
        if (Find(id) is { } parent)
            parent.SetChildrenCount(parent.ChildrenCount + change);
    }

    private Account? Find(Guid id) => id == Guid.Empty ? null : findAccount(id);
}
