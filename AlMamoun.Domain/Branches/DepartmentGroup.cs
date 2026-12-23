namespace AlMamoun.Domain.Branches;

/// <summary>مجموعة مواد لقسم. الجدول: DepartmentGroups000</summary>
public class DepartmentGroup : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid GroupId { get; private set; }  // GroupID
    public Guid ParentId { get; private set; }  // ParentID

    private DepartmentGroup() { }

    public DepartmentGroup(Guid groupId)
    {
        GroupId = NotEmpty(groupId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, Guid? parentId = null)
    {
        Number = number ?? Number;
        ParentId = parentId ?? ParentId;
    }
}
