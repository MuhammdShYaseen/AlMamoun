using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>
/// الفروع التي يصل إليها المستخدم: درجة 1 قراءة و2 كتابة. لا يوجد إذا كانت الفروع غير مفعّلة أو أقل من فرعين.
/// المصدر: prcUser_RebuildSecurityTable و prcBranch_Optimize.
/// </summary>
public sealed class BranchReach
{
    private const int Read = 1;
    private const int Write = 2;

    private readonly Dictionary<Guid, string> _names;
    private readonly List<Guid> _writable;

    internal BranchReach(IReadOnlyCollection<Branch> all, PermissionLevels levels)
    {
        int LevelOf(Branch b) => levels.Of(PermissionSubject.Branch, PermissionOperation.Enter, b.Id);
        _names = all.ToDictionary(b => b.Id, b => LocalName.Of(b.Name, b.LatinName));
        _writable = [.. all.Where(b => LevelOf(b) >= Write).Select(b => b.Id)];
        var readable = all.Where(b => LevelOf(b) >= Read).ToList();
        Readable = readable.ConvertAll(b => b.Id);
        ReadMask = readable.Aggregate(0L, (mask, b) => mask | b.Mask);
        Default = Branch.DefaultOf(all, _writable);
        DefaultOfCards = Default ?? Branch.DefaultOf(all, Readable);
    }

    public List<Guid> Readable { get; }

    /// <summary>خانات فروعه في BranchMask البطاقات.</summary>
    public long ReadMask { get; }

    /// <summary>ما يُدخله بلا فرع يأخذ أول فرع يكتب فيه. المصدر: fnBranch_getDefaultGuid مع فروع المستخدم.</summary>
    public Branch? Default { get; }

    /// <summary>بطاقته الجديدة تأخذ فرعاً يراها فيه.</summary>
    public Branch? DefaultOfCards { get; }

    public bool CanRead(Guid branchId) => branchId == Guid.Empty || Readable.Contains(branchId);

    public bool CanWrite(Guid branchId) => branchId == Guid.Empty || _writable.Contains(branchId);

    public bool Shows(long branchMask) => branchMask == 0 || (branchMask & ReadMask) != 0;

    public void EnsureCanRead(Guid branchId) => Ensure(CanRead(branchId), branchId, PermissionOperation.Browse);

    public void EnsureCanWrite(Guid branchId) => Ensure(CanWrite(branchId), branchId, PermissionOperation.Modify);

    private void Ensure(bool isAllowed, Guid branchId, PermissionOperation operation)
    {
        if (!isAllowed)
            throw CardAccess.Denied(PermissionSubject.Branch, operation, _names.GetValueOrDefault(branchId, ""));
    }
}
