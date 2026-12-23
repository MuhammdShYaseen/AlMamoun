namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>طاولة. الجدول: RestTable000</summary>
public class RestaurantTable : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public int Cover { get; private set; }
    public Guid DepartmentId { get; private set; }  // DepartmentID
    public int Security { get; private set; }
    public long BranchMask { get; private set; }

    private RestaurantTable() { }

    public RestaurantTable(Guid departmentId)
    {
        DepartmentId = NotEmpty(departmentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, int? cover = null, int? security = null, long? branchMask = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Cover = cover ?? Cover;
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
    }
}
