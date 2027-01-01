namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>مستودع. الجدول: st000</summary>
public class Store : CardEntity, IGuardedCard
{
    Guid IGuardedCard.ParentCardId => ParentId;

    public string Notes { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Keeper { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public int Type { get; private set; }
    public long BranchMask { get; private set; }  // branchMask
    public StoreKind Kind { get; private set; }
    public decimal StorageCapacity { get; private set; }
    public bool IsActive { get; private set; }

    private Store() { }

    public Store(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, string? address = null, string? keeper = null, Guid? accountId = null, int? type = null,
        long? branchMask = null, StoreKind? kind = null, decimal? storageCapacity = null, bool? isActive = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        Address = Limit(address, Address, 250);
        Keeper = Limit(keeper, Keeper, 250);
        AccountId = accountId ?? AccountId;
        Type = type ?? Type;
        BranchMask = branchMask ?? BranchMask;
        Kind = kind ?? Kind;
        StorageCapacity = storageCapacity ?? StorageCapacity;
        IsActive = isActive ?? IsActive;
    }

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0110", "MamE0111");
        ParentId = newParentId;
    }

    /// <param name="inUse">هل للمستودع أبناء أو فيه مواد؟</param>
    public void EnsureCanChangeKind(StoreKind newKind, bool inUse) =>
        Ensure(newKind == Kind || !inUse, "CardType", Messages.CardTypeLocked, this);

    public void EnsureHoldsMaterials() =>
        Ensure(Kind == StoreKind.Normal, "StoreKind", Messages.CollectiveStoreNotAllowed, this);

    public void EnsureCanDelete(bool hasChildren, bool isUsed)
    {
        Ensure(!hasChildren, "MamE0112", Messages.StoreHasChildren, this);
        Ensure(!isUsed, "MamE00113", Messages.StoreInUse, this);
    }
}
