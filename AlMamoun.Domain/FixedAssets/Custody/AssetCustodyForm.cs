namespace AlMamoun.Domain.FixedAssets.Custody;

/// <summary>محضر تسليم أو استلام عهدة. الجدول: AssetPossessionsForm000</summary>
public class AssetCustodyForm : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public Guid Employee { get; private set; }
    public Guid BranchId { get; private set; }
    public int OperationType { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Number2 { get; private set; }

    private AssetCustodyForm() { }

    public AssetCustodyForm(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, Guid? employee = null, Guid? branchId = null,
        int? operationType = null, DateTime? date = null, string? notes = null, int? number2 = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        Employee = employee ?? Employee;
        BranchId = branchId ?? BranchId;
        OperationType = operationType ?? OperationType;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        Number2 = number2 ?? Number2;
    }
}
