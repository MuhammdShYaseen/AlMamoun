namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>تصنيف تحاليل. الجدول: hosAnaCat000</summary>
public class AnalysisCategory : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Type { get; private set; }  // type

    protected override int NameLength => 100;

    private AnalysisCategory() { }

    public AnalysisCategory(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        int? type = null)
    {
        SetCard(code, name, latinName, number, security);
        Type = type ?? Type;
    }

    /// <param name="newParentIsUsed">هل التصنيف الأب مستخدم؟</param>
    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf, bool newParentIsUsed)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0515", "MamE0516");
        Ensure(!newParentIsUsed, "MamE0517", Messages.AnalysisCategoryParentInUse);
        ParentId = newParentId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0508", Messages.AnalysisCategoryInUse, this);
}
