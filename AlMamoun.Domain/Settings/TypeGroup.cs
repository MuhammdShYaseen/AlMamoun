namespace AlMamoun.Domain.Settings;

/// <summary>مجموعة أنماط في القوائم. الجدول: TypesGroup000</summary>
public class TypeGroup : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Type { get; private set; }

    private TypeGroup() { }

    public TypeGroup(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, int? type = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        Type = type ?? Type;
    }
}
