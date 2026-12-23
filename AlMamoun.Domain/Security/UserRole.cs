namespace AlMamoun.Domain.Security;

/// <summary>ربط مستخدم بدور. الجدول: rt000</summary>
public class UserRole : AggregateRoot
{
    public Guid UserId { get; private set; }  // ChildGUID
    public Guid RoleId { get; private set; }  // ParentGUID

    private UserRole() { }

    public UserRole(Guid roleId, Guid userId)
    {
        RoleId = NotEmpty(roleId);
        UserId = NotEmpty(userId);
    }
}
