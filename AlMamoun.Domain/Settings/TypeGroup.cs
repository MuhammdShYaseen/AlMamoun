namespace AlMamoun.Domain.Settings;

/// <summary>مجموعة أنماط في القوائم. الجدول: TypesGroup000</summary>
public class TypeGroup : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public TypeGroupKind Kind { get; private set; }  // Type

    private TypeGroup() { }

    public TypeGroup(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null) =>
        SetCard(code, name, latinName, number, security);

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "TypeGroupParent", "TypeGroupCycle");
        ParentId = newParentId;
        Kind = newParentId == Guid.Empty ? TypeGroupKind.Main : TypeGroupKind.Sub;
    }
}
