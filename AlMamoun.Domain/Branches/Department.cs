namespace AlMamoun.Domain.Branches;

/// <summary>قسم. الجدول: Department000</summary>
public class Department : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentID
    public string Notes { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }  // BranchID
    public int PrinterId { get; private set; }  // PrinterID

    private Department() { }

    public Department(string code, string name, Guid parentId)
    {
        SetCard(code, name);
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, Guid? branchId = null, int? printerId = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        BranchId = branchId ?? BranchId;
        PrinterId = printerId ?? PrinterId;
    }
}
