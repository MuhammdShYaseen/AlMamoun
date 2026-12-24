namespace AlMamoun.Domain.Manufacturing.Forms;

/// <summary>نموذج تصنيع. الجدول: FM000</summary>
public class ManufacturingForm : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Designer { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }  // branchMask
    public Guid ParentForm { get; private set; }
    public decimal StandardTime { get; private set; }
    public int IsHideForm { get; private set; }

    private ManufacturingForm() { }

    public ManufacturingForm(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, string? designer = null,
        string? latinName = null, long? branchMask = null, Guid? parentForm = null, decimal? standardTime = null,
        int? isHideForm = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        Designer = Limit(designer, Designer, 250);
        LatinName = Limit(latinName, LatinName, 250);
        BranchMask = branchMask ?? BranchMask;
        ParentForm = parentForm ?? ParentForm;
        StandardTime = standardTime ?? StandardTime;
        IsHideForm = isHideForm ?? IsHideForm;
    }

    private readonly List<FormMachine> _machines = [];
    private readonly List<FormWorker> _workers = [];

    public IReadOnlyList<FormMachine> Machines => _machines;
    public IReadOnlyList<FormWorker> Workers => _workers;

    public void AddMachine(FormMachine machine)
    {
        machine.AttachTo(Id);
        _machines.Add(machine);
    }

    public void RemoveMachine(Guid id) => _machines.RemoveAll(x => x.Id == id);

    public void AddWorker(FormWorker worker)
    {
        worker.AttachTo(Id);
        _workers.Add(worker);
    }

    public void RemoveWorker(Guid id) => _workers.RemoveAll(x => x.Id == id);

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0100", Messages.ManufacturingFormInUse);
}
