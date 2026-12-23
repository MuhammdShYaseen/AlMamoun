namespace AlMamoun.Domain.Hospital.Surgery;

/// <summary>عملية جراحية لمريض. الجدول: hosFSurgery000</summary>
public class Surgery : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public DateTime BeginDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public string Description { get; private set; } = string.Empty;  // Desc
    public decimal Temperature { get; private set; }  // Tempreture
    public decimal Pressure { get; private set; }
    public string AnesthesiaStartWay { get; private set; } = string.Empty;  // NarStartWay
    public string AnesthesiaTanbeeb { get; private set; } = string.Empty;  // NarTanbeeb
    public string AnesthesiaFollowing { get; private set; } = string.Empty;  // NarFollowing
    public int AnesthesiaBreathing { get; private set; }  // NarBreathing
    public string AnesthesiaLiquids { get; private set; } = string.Empty;  // NarLiquids
    public string AnesthesiaBlood { get; private set; } = string.Empty;  // NarBlood
    public DateTime AnesthesiaStartDate { get; private set; } = NoDate;  // NarStartDate
    public DateTime AnesthesiaEndDate { get; private set; } = NoDate;  // NarEndDate
    public int Security { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid SiteId { get; private set; }  // SiteGUID
    public decimal RoomCost { get; private set; }
    public Guid PatientBillId { get; private set; }  // PatientBillGuid
    public Guid SurgeryBillId { get; private set; }  // SurgeryBillGuid
    public Guid RoomCostEntryId { get; private set; }  // RoomCostEntryGUID
    public Guid WorkersEntryId { get; private set; }  // WorkersEntryGUID
    public Guid OperationId { get; private set; }  // OperationGUID
    public Guid AnesthetistEntryId { get; private set; }  // AnesthetistEntryGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal

    private Surgery() { }

    public Surgery(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? fileId = null, DateTime? beginDate = null, DateTime? endDate = null,
        string? description = null, decimal? temperature = null, decimal? pressure = null,
        string? anesthesiaStartWay = null, string? anesthesiaTanbeeb = null, string? anesthesiaFollowing = null,
        int? anesthesiaBreathing = null, string? anesthesiaLiquids = null, string? anesthesiaBlood = null,
        DateTime? anesthesiaStartDate = null, DateTime? anesthesiaEndDate = null, int? security = null,
        string? name = null, Guid? siteId = null, decimal? roomCost = null, Guid? patientBillId = null,
        Guid? surgeryBillId = null, Guid? roomCostEntryId = null, Guid? workersEntryId = null,
        Guid? operationId = null, Guid? anesthetistEntryId = null, Guid? currencyId = null,
        decimal? currencyRate = null)
    {
        Number = number ?? Number;
        FileId = fileId ?? FileId;
        BeginDate = beginDate ?? BeginDate;
        EndDate = endDate ?? EndDate;
        Description = Limit(description, Description, 250);
        Temperature = temperature ?? Temperature;
        Pressure = pressure ?? Pressure;
        AnesthesiaStartWay = Limit(anesthesiaStartWay, AnesthesiaStartWay, 250);
        AnesthesiaTanbeeb = Limit(anesthesiaTanbeeb, AnesthesiaTanbeeb, 250);
        AnesthesiaFollowing = Limit(anesthesiaFollowing, AnesthesiaFollowing, 250);
        AnesthesiaBreathing = anesthesiaBreathing ?? AnesthesiaBreathing;
        AnesthesiaLiquids = Limit(anesthesiaLiquids, AnesthesiaLiquids, 250);
        AnesthesiaBlood = Limit(anesthesiaBlood, AnesthesiaBlood, 250);
        AnesthesiaStartDate = anesthesiaStartDate ?? AnesthesiaStartDate;
        AnesthesiaEndDate = anesthesiaEndDate ?? AnesthesiaEndDate;
        Security = security ?? Security;
        Name = NotBlank(name, Name, 100);
        SiteId = siteId ?? SiteId;
        RoomCost = roomCost ?? RoomCost;
        PatientBillId = patientBillId ?? PatientBillId;
        SurgeryBillId = surgeryBillId ?? SurgeryBillId;
        RoomCostEntryId = roomCostEntryId ?? RoomCostEntryId;
        WorkersEntryId = workersEntryId ?? WorkersEntryId;
        OperationId = operationId ?? OperationId;
        AnesthetistEntryId = anesthetistEntryId ?? AnesthetistEntryId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }

    private readonly List<SurgeryStaff> _staff = [];
    private readonly List<SurgeryMaterial> _materials = [];

    public IReadOnlyList<SurgeryStaff> Staff => _staff;
    public IReadOnlyList<SurgeryMaterial> Materials => _materials;

    public void AddStaff(SurgeryStaff staff)
    {
        staff.AttachTo(Id, _staff.Count == 0 ? 1 : _staff.Max(x => x.Number) + 1);
        _staff.Add(staff);
    }

    public void RemoveStaff(Guid id) => _staff.RemoveAll(x => x.Id == id);

    public void AddMaterial(SurgeryMaterial material)
    {
        material.AttachTo(Id, _materials.Count == 0 ? 1 : _materials.Max(x => x.Number) + 1);
        _materials.Add(material);
    }

    public void RemoveMaterial(Guid id) => _materials.RemoveAll(x => x.Id == id);
}
