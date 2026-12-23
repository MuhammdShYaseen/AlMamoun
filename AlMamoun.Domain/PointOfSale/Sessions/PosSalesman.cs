namespace AlMamoun.Domain.PointOfSale.Sessions;

/// <summary>بائع في نقطة البيع. الجدول: Salesman000</summary>
public class PosSalesman : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public DateTime StartTime { get; private set; } = NoDate;
    public DateTime EndTime { get; private set; } = NoDate;
    public Guid DepartmentId { get; private set; }  // DepartmentID
    public string Notes { get; private set; } = string.Empty;
    public int FinishInNextDay { get; private set; }
    public int InWork { get; private set; }
    public int Security { get; private set; }

    private PosSalesman() { }

    public PosSalesman(Guid departmentId)
    {
        DepartmentId = NotEmpty(departmentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startTime = null, DateTime? endTime = null, string? notes = null,
        int? finishInNextDay = null, int? inWork = null, int? security = null)
    {
        Number = number ?? Number;
        StartTime = startTime ?? StartTime;
        EndTime = endTime ?? EndTime;
        Notes = Limit(notes, Notes, 250);
        FinishInNextDay = finishInNextDay ?? FinishInNextDay;
        InWork = inWork ?? InWork;
        Security = security ?? Security;
    }
}
