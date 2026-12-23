namespace AlMamoun.Domain.Accounting.Allotments;

/// <summary>بطاقة تخصيص مصاريف على أشهر. الجدول: Allotment000</summary>
public class Allotment : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public long BranchMask { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGuid
    public string Notes { get; private set; } = string.Empty;

    private Allotment() { }

    public Allotment(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, int? security = null, long? branchMask = null, Guid? branchId = null,
        string? notes = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
        BranchId = branchId ?? BranchId;
        Notes = Limit(notes, Notes, 250);
    }
}
