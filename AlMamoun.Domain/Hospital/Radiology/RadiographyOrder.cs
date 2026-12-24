namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>طلب أشعة. الجدول: hosRadioGraphyOrder000</summary>
public class RadiographyOrder : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid FileId { get; private set; }  // FileGUID
    public Guid PatientId { get; private set; }  // PatientGUID
    public Guid AccountId { get; private set; }  // AccGUID
    public DateTime Date { get; private set; } = NoDate;
    public int Status { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid PayId { get; private set; }  // PayGUID
    public Guid DoctorId { get; private set; }  // DoctorGUID
    public Guid BillId { get; private set; }  // BillGUID
    public Guid StatusId { get; private set; }  // StatusGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public int CurrencyRate { get; private set; }  // CurrencyVal
    public Guid BranchId { get; private set; }
    public Guid EntryId { get; private set; }  // EntryGuid

    private RadiographyOrder() { }

    public RadiographyOrder(Guid patientId)
    {
        PatientId = NotEmpty(patientId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, Guid? fileId = null, Guid? accountId = null, DateTime? date = null,
        int? status = null, string? notes = null, int? security = null, Guid? payId = null, Guid? doctorId = null,
        Guid? billId = null, Guid? statusId = null, Guid? currencyId = null, int? currencyRate = null,
        Guid? branchId = null, Guid? entryId = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        FileId = fileId ?? FileId;
        AccountId = accountId ?? AccountId;
        Date = date ?? Date;
        Status = status ?? Status;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        PayId = payId ?? PayId;
        DoctorId = doctorId ?? DoctorId;
        BillId = billId ?? BillId;
        StatusId = statusId ?? StatusId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        BranchId = branchId ?? BranchId;
        EntryId = entryId ?? EntryId;
    }

    private readonly List<RadiographyOrderItem> _items = [];
    private readonly List<RadiographyOrderStaff> _staff = [];

    public IReadOnlyList<RadiographyOrderItem> Items => _items;
    public IReadOnlyList<RadiographyOrderStaff> Staff => _staff;

    public void AddItem(RadiographyOrderItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddStaff(RadiographyOrderStaff staff)
    {
        staff.AttachTo(Id, _staff.Count == 0 ? 1 : _staff.Max(x => x.Number) + 1);
        _staff.Add(staff);
    }

    public void RemoveStaff(Guid id) => _staff.RemoveAll(x => x.Id == id);
}
