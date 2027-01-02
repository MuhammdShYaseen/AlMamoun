using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>
/// ترحيل القيد وفك ترحيله: يفحص الأسطر، ثم يحدّث الحسابات ومراكز الكلفة وكل آبائها.
/// المصدر: trg_ce000_CheckConstraints و trg_ce000_post و prcEntry_post.
/// </summary>
/// <param name="findAccount">يعيد الحساب أو null. يجب أن يعيد الكائن نفسه عند تكرار المعرّف.</param>
/// <param name="findCostCenter">يعيد مركز الكلفة أو null. يجب أن يعيد الكائن نفسه عند تكرار المعرّف.</param>
public sealed class JournalEntryPosting(Func<Guid, Account?> findAccount, Func<Guid, CostCenter?> findCostCenter)
{
    /// <param name="voucherAccountId">حساب السند الرئيسي (الصندوق مثلاً): لا يفرض عليه مركز كلفة.</param>
    public IReadOnlyList<DomainWarning> Post(
        JournalEntry entry, DateTime now, JournalEntryType? type = null, Guid voucherAccountId = default)
    {
        Check(entry);
        foreach (var line in entry.Lines)
            RequireCostCenter(line, type, voucherAccountId);

        var warnings = entry.MarkPosted(now);
        Apply(entry, 1, warnings);
        return warnings;
    }

    /// <summary>حسابات القيد ومراكزه موجودة وتقبل القيد. يُفحص عند الحفظ أيضاً، لا عند الترحيل وحده. المصدر: trg_ce000_CheckConstraints.</summary>
    public void Check(JournalEntry entry)
    {
        foreach (var line in entry.Lines)
        {
            var account = findAccount(line.AccountId);
            if (account is null || !account.AcceptsEntries)
                throw new DomainException("MamE0045", Messages.EntryLineAccountInvalid, line.Number);
            // رصيد الأب هو مجموع أبنائه، فقيد عليه مباشرة يُفسد المجموع. المصدر: prcCheckDB_en_Accounts
            account.EnsureLeaf();
            if (line.ContraAccountId != Guid.Empty && findAccount(line.ContraAccountId) is null)
                throw new DomainException("MamE0046", Messages.EntryLineContraAccountNotFound, line.Number);
            if (line.CostCenterId != Guid.Empty && findCostCenter(line.CostCenterId) is null)
                throw new DomainException("MamE0047", Messages.EntryLineCostCenterNotFound, line.Number);
        }
    }

    public void Unpost(JournalEntry entry)
    {
        entry.MarkUnposted();
        Apply(entry, -1, []);
    }

    /// <summary>الإلزام بمركز الكلفة عند الترحيل وحده كالأصل: القيد غير المرحّل يُحفظ ويُكمل لاحقاً.</summary>
    private void RequireCostCenter(JournalEntryLine line, JournalEntryType? type, Guid voucherAccountId)
    {
        var account = findAccount(line.AccountId)!;
        if (account.ForceCostCenter && line.CostCenterId == Guid.Empty)
            line.UseCostCenter(account.CostCenterId);
        if (line.CostCenterId != Guid.Empty)
        {
            // مركز الحساب نفسه قد يكون محذوفاً
            if (findCostCenter(line.CostCenterId) is null)
                throw new DomainException("MamE0047", Messages.EntryLineCostCenterNotFound, line.Number);
        }
        else if (line.AccountId != voucherAccountId)
        {
            if (type?.ForceCostCenter == true)
                throw new DomainException("MamE0050", Messages.EntryTypeRequiresCostCenter, type.Name, account);
            if (account.ForceCostCenter)
                throw new DomainException("MamE0049", Messages.AccountRequiresCostCenter, account);
        }
    }

    private void Apply(JournalEntry entry, int sign, List<DomainWarning> warnings)
    {
        foreach (var group in entry.Lines.GroupBy(l => l.AccountId))
        {
            var debit = sign * group.Sum(l => l.Debit);
            var credit = sign * group.Sum(l => l.Credit);
            for (var account = findAccount(group.Key); account is not null; account = Parent(account.ParentId, findAccount))
                if (account.ApplyPosting(debit, credit) is { } warning)
                    warnings.Add(warning);
        }

        foreach (var group in entry.Lines.Where(l => l.CostCenterId != Guid.Empty).GroupBy(l => l.CostCenterId))
        {
            var debit = sign * group.Sum(l => l.Debit);
            var credit = sign * group.Sum(l => l.Credit);
            for (var center = findCostCenter(group.Key); center is not null; center = Parent(center.ParentId, findCostCenter))
                center.ApplyPosting(debit, credit);
        }
    }

    private static T? Parent<T>(Guid parentId, Func<Guid, T?> find) where T : class =>
        parentId == Guid.Empty ? null : find(parentId);
}
