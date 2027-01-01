namespace AlMamoun.Domain.Branches;

/// <summary>فرع. الجدول: br000</summary>
public class Branch : CardEntity
{
    public string Phone1 { get; private set; } = string.Empty;
    public string Phone2 { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public string Prefix { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGUID

    /// <summary>خانة الفرع في BranchMask البطاقات. المصدر: fnGetBranchMask.</summary>
    public long Mask => Number is >= 1 and <= MaxCount ? 1L << (Number - 1) : 0;

    /// <summary>عدد خانات BranchMask.</summary>
    private const int MaxCount = 63;

    private Branch() { }

    public Branch(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? security = null,
        string? phone1 = null, string? phone2 = null, string? address = null, string? notes = null,
        string? prefix = null)
    {
        SetCard(code, name, latinName, security: security);
        Phone1 = Limit(phone1, Phone1, 100);
        Phone2 = Limit(phone2, Phone2, 100);
        Address = Limit(address, Address, 250);
        Notes = Limit(notes, Notes, 250);
        Prefix = Limit(prefix, Prefix, 100);
    }

    /// <summary>يأخذ أصغر رقم غير مستعمل، لأن الرقم يحدد خانة الفرع في البطاقات. المصدر: fnGetNewBranchNumber.</summary>
    public void TakeFreeNumber(IReadOnlyCollection<int> used)
    {
        var number = Enumerable.Range(1, MaxCount).FirstOrDefault(n => !used.Contains(n));
        Ensure(number > 0, "BranchLimit", Messages.BranchLimitReached, MaxCount);
        SetCard(number: number);
    }

    /// <summary>الفرع الذي حُذف آخر أبنائه يأخذ رقم الابن، فتبقى بطاقات الابن ظاهرة فيه. المصدر: trg_br000_delete.</summary>
    public void TakeNumberOf(Branch lastChild) => SetCard(number: lastChild.Number);

    /// <summary>هل تظهر البطاقة في هذا الفرع؟ البطاقة التي لم تُربط بفرع تظهر في كل الفروع.</summary>
    public bool Includes(IBranchCard card) => card.BranchMask == 0 || (card.BranchMask & Mask) != 0;

    /// <summary>
    /// الفرع الذي يأخذه ما لم يُحدَّد فرعه: صاحب أصغر رقم من الفروع التي ليس تحتها فروع.
    /// ويعيد null إذا كان في الملف أقل من فرعين، لأن الفروع لا تعمل قبل ذلك. المصدر: fnBranch_getDefaultGuid و prcBranch_Optimize.
    /// </summary>
    /// <param name="allowed">الفروع التي يصل إليها المستخدم. null لكل الفروع.</param>
    public static Branch? DefaultOf(IReadOnlyCollection<Branch> all, IReadOnlyCollection<Guid>? allowed = null) =>
        all.Count < 2 ? null : all.Where(b => !b.IsMainIn(all) && allowed?.Contains(b.Id) != false).MinBy(b => b.Number);

    /// <summary>الفرع الرئيسي تحته فروع، والمستندات والبطاقات تُربط بفروعه لا به.</summary>
    public bool IsMainIn(IEnumerable<Branch> all) => all.Any(b => b.ParentId == Id);

    public void EnsureNotMain(IEnumerable<Branch> all) =>
        Ensure(!IsMainIn(all), "MainCard", Messages.MainCardNotAllowed, this);

    /// <summary>الفرع المستعمل لا يصبح رئيسياً. المصدر: trg_br000_general.</summary>
    public void EnsureCanBecomeMain(bool isUsed) =>
        Ensure(!isUsed, "MamE0083", Messages.BranchUsedCannotBeMain, this);

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0091", "MamE0092");
        ParentId = newParentId;
    }

    public void EnsureCanDelete(bool hasChildren, bool isUsed)
    {
        Ensure(!hasChildren, "MamE0093", Messages.BranchHasChildren, this);
        Ensure(!isUsed, "MamE0082", Messages.BranchInUse, this);
    }
}
