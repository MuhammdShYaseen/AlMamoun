namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مجموعة مواد. الجدول: gr000</summary>
public class MaterialGroup : CardEntity, IGuardedCard
{
    Guid IGuardedCard.ParentCardId => ParentId;

    public string Notes { get; private set; } = string.Empty;
    public int Type { get; private set; }
    public decimal Vat { get; private set; }  // VAT
    public Guid ParentId { get; private set; }  // ParentGUID
    public long BranchMask { get; private set; }  // branchMask
    public MaterialGroupKind Kind { get; private set; }

    private MaterialGroup() { }

    public MaterialGroup(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, int? type = null, decimal? vat = null, long? branchMask = null, MaterialGroupKind? kind = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        Type = type ?? Type;
        Vat = vat ?? Vat;
        BranchMask = branchMask ?? BranchMask;
        Kind = kind ?? Kind;
    }

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0280", "MamE0281");
        ParentId = newParentId;
    }

    /// <summary>المجموعة التجميعية قائمة مواد فقط: لا توضع تحتها مواد ولا مجموعات.</summary>
    public void EnsureHoldsCards() =>
        Ensure(Kind == MaterialGroupKind.Normal, "MaterialGroupKind", Messages.CollectiveGroupNotAllowed, this);

    /// <param name="inUse">هل تحت المجموعة مواد أو مجموعات؟</param>
    public void EnsureCanChangeKind(MaterialGroupKind newKind, bool inUse) =>
        Ensure(newKind == Kind || !inUse, "CardType", Messages.CardTypeLocked, this);
}
