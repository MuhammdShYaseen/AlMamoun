namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>إضبارة مريض. الجدول: hosPFile000</summary>
public class PatientFile : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid SiteId { get; private set; }  // SiteGUID
    public Guid Class { get; private set; }
    public Guid PatientId { get; private set; }  // PatientGUID
    public Guid DoctorId { get; private set; }  // DoctorGUID
    public string MealType { get; private set; } = string.Empty;
    public DateTime DateIn { get; private set; } = NoDate;
    public DateTime DateOut { get; private set; } = NoDate;
    public string InitialDiagnosis { get; private set; } = string.Empty;  // InitDiag
    public bool EntranceType { get; private set; }
    public bool Accompanying { get; private set; }
    public string PoliceNo { get; private set; } = string.Empty;
    public DateTime PoliceDate { get; private set; } = NoDate;
    public Guid GuarantorId { get; private set; }  // GuarantorGUID
    public string GRelation { get; private set; } = string.Empty;
    public Guid CostCenterId { get; private set; }  // CostGUID
    public int Status { get; private set; }
    public int Security { get; private set; }
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid MedicineConsEntryId { get; private set; }  // MedConsEntryGUID
    public Guid ConsumedBillId { get; private set; }  // ConsumedBillGUID
    public Guid BedId { get; private set; }  // BedGUID
    public Guid FirstStayId { get; private set; }  // FirstStayGUID
    public Guid BranchId { get; private set; }
    public Guid ReservationId { get; private set; }  // ReservationGuid
    public int ClinicalTestSecurity { get; private set; }
    public int StaySecurity { get; private set; }
    public int GeneralOperationSecurity { get; private set; }
    public int MedicineConsSecurity { get; private set; }  // MedConsSecurity
    public int DoctorFollowingSecurity { get; private set; }
    public int NurseFollowingSecurity { get; private set; }
    public int ConsumedSecurity { get; private set; }
    public int FileType { get; private set; }
    public string FileNotes { get; private set; } = string.Empty;

    private PatientFile() { }

    public PatientFile(Guid patientId)
    {
        PatientId = NotEmpty(patientId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, Guid? siteId = null, Guid? @class = null, Guid? doctorId = null,
        string? mealType = null, DateTime? dateIn = null, DateTime? dateOut = null, string? initialDiagnosis = null,
        bool? entranceType = null, bool? accompanying = null, string? policeNo = null, DateTime? policeDate = null,
        Guid? guarantorId = null, string? gRelation = null, Guid? costCenterId = null, int? status = null,
        int? security = null, Guid? accountId = null, Guid? medicineConsEntryId = null, Guid? consumedBillId = null,
        Guid? bedId = null, Guid? firstStayId = null, Guid? branchId = null, Guid? reservationId = null,
        int? clinicalTestSecurity = null, int? staySecurity = null, int? generalOperationSecurity = null,
        int? medicineConsSecurity = null, int? doctorFollowingSecurity = null, int? nurseFollowingSecurity = null,
        int? consumedSecurity = null, int? fileType = null, string? fileNotes = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        SiteId = siteId ?? SiteId;
        Class = @class ?? Class;
        DoctorId = doctorId ?? DoctorId;
        MealType = Limit(mealType, MealType, 100);
        DateIn = dateIn ?? DateIn;
        DateOut = dateOut ?? DateOut;
        InitialDiagnosis = Limit(initialDiagnosis, InitialDiagnosis, 250);
        EntranceType = entranceType ?? EntranceType;
        Accompanying = accompanying ?? Accompanying;
        PoliceNo = Limit(policeNo, PoliceNo, 100);
        PoliceDate = policeDate ?? PoliceDate;
        GuarantorId = guarantorId ?? GuarantorId;
        GRelation = Limit(gRelation, GRelation, 100);
        CostCenterId = costCenterId ?? CostCenterId;
        Status = status ?? Status;
        Security = security ?? Security;
        AccountId = accountId ?? AccountId;
        MedicineConsEntryId = medicineConsEntryId ?? MedicineConsEntryId;
        ConsumedBillId = consumedBillId ?? ConsumedBillId;
        BedId = bedId ?? BedId;
        FirstStayId = firstStayId ?? FirstStayId;
        BranchId = branchId ?? BranchId;
        ReservationId = reservationId ?? ReservationId;
        ClinicalTestSecurity = clinicalTestSecurity ?? ClinicalTestSecurity;
        StaySecurity = staySecurity ?? StaySecurity;
        GeneralOperationSecurity = generalOperationSecurity ?? GeneralOperationSecurity;
        MedicineConsSecurity = medicineConsSecurity ?? MedicineConsSecurity;
        DoctorFollowingSecurity = doctorFollowingSecurity ?? DoctorFollowingSecurity;
        NurseFollowingSecurity = nurseFollowingSecurity ?? NurseFollowingSecurity;
        ConsumedSecurity = consumedSecurity ?? ConsumedSecurity;
        FileType = fileType ?? FileType;
        FileNotes = Limit(fileNotes, FileNotes, 250);
    }
}
