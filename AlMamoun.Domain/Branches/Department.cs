namespace AlMamoun.Domain.Branches;

/// <summary>قسم بيع في فرع: مجموعات مواده، وطابعة طلباته. الجدول: Department000</summary>
public class Department : CardEntity
{
    /// <summary>القسم الذي لا تُطبع طلباته. المصدر: POSGetItemsPrinterID.</summary>
    public const int NoPrinter = -1;

    public Guid ParentId { get; private set; }  // ParentID
    public string Notes { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }  // BranchID
    public int PrinterId { get; private set; } = NoPrinter;  // PrinterID

    private Department() { }

    public Department(string code, string name)
    {
        SetCard(code, name);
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

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "DepartmentParent", "DepartmentCycle");
        ParentId = newParentId;
    }
}
