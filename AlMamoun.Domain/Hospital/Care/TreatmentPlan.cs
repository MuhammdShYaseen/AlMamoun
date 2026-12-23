namespace AlMamoun.Domain.Hospital.Care;

/// <summary>خطة علاج. الجدول: HosTreatmentPlan000</summary>
public class TreatmentPlan : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Dose { get; private set; }
    public decimal Every { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public DateTime StartTime { get; private set; } = NoDate;
    public int Priority { get; private set; }
    public int Status { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public DateTime DoseTime { get; private set; } = NoDate;
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid Branch { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public Guid BillId { get; private set; }  // BillGuid
    public int Unit { get; private set; }  // unity

    private TreatmentPlan() { }

    public TreatmentPlan(Guid fileId, Guid materialId)
    {
        FileId = NotEmpty(fileId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? dose = null, decimal? every = null, decimal? quantity = null,
        DateTime? startTime = null, int? priority = null, int? status = null, string? notes = null,
        int? security = null, DateTime? doseTime = null, Guid? storeId = null, Guid? branch = null,
        string? code = null, Guid? billId = null, int? unit = null)
    {
        Number = number ?? Number;
        Dose = dose ?? Dose;
        Every = every ?? Every;
        Quantity = quantity ?? Quantity;
        StartTime = startTime ?? StartTime;
        Priority = priority ?? Priority;
        Status = status ?? Status;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        DoseTime = doseTime ?? DoseTime;
        StoreId = storeId ?? StoreId;
        Branch = branch ?? Branch;
        Code = Limit(code, Code, 100);
        BillId = billId ?? BillId;
        Unit = unit ?? Unit;
    }

    private readonly List<TreatmentDose> _doses = [];

    public IReadOnlyList<TreatmentDose> Doses => _doses;

    public void AddDose(TreatmentDose dose)
    {
        dose.AttachTo(Id);
        _doses.Add(dose);
    }

    public void RemoveDose(Guid id) => _doses.RemoveAll(x => x.Id == id);
}
