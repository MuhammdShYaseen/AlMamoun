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

    private Branch() { }

    public Branch(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? phone1 = null, string? phone2 = null, string? address = null, string? notes = null,
        string? prefix = null)
    {
        SetCard(code, name, latinName, number, security);
        Phone1 = Limit(phone1, Phone1, 100);
        Phone2 = Limit(phone2, Phone2, 100);
        Address = Limit(address, Address, 250);
        Notes = Limit(notes, Notes, 250);
        Prefix = Limit(prefix, Prefix, 100);
    }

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
