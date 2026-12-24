namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>خطة تصنيع. الجدول: MNPS000</summary>
public class ManufacturingPlan : AggregateRoot, IBranchDocument
{
    public string Code { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public int State { get; private set; }
    public int Security { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGuid
    public int Number { get; private set; }  // Number (float)

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, DateTime? startDate = null, DateTime? endDate = null, string? notes = null,
        int? state = null, int? security = null, Guid? branchId = null, int? number = null)
    {
        Code = Limit(code, Code, 100);
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Notes = Limit(notes, Notes, 250);
        State = state ?? State;
        Security = security ?? Security;
        BranchId = branchId ?? BranchId;
        Number = number ?? Number;
    }

    private readonly List<ManufacturingPlanItem> _items = [];

    public IReadOnlyList<ManufacturingPlanItem> Items => _items;

    public void AddItem(ManufacturingPlanItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
