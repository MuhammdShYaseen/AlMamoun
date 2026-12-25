namespace AlMamoun.Domain.Branches;

/// <summary>مجموعة مواد لقسم. الجدول: DepartmentGroups000</summary>
public class DepartmentGroup : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid GroupId { get; private set; }  // GroupID
    public Guid ParentId { get; private set; }  // ParentID

    private DepartmentGroup() { }

    public DepartmentGroup(Guid departmentId, Guid groupId, int number)
    {
        ParentId = NotEmpty(departmentId);
        GroupId = NotEmpty(groupId);
        Number = number;
    }
}
