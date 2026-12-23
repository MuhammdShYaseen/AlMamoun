namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>مريض. الجدول: hosPatient000</summary>
public class Patient : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public int Weight { get; private set; }  // weight
    public int Length { get; private set; }  // length
    public int Skull { get; private set; }  // skull
    public string Blood { get; private set; } = string.Empty;
    public string MedicineSens { get; private set; } = string.Empty;  // MedSens
    public string AlmSens { get; private set; } = string.Empty;
    public string Brothers { get; private set; } = string.Empty;
    public string OtherRelations { get; private set; } = string.Empty;
    public string PreviousJob { get; private set; } = string.Empty;  // PrevJob
    public int Smoke { get; private set; }
    public int Drink { get; private set; }
    public string Habits { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid PersonId { get; private set; }  // PersonGUID
    public string Kind { get; private set; } = string.Empty;
    public int Gender { get; private set; }
    public Guid PictureId { get; private set; }  // PictureGUID

    private Patient() { }

    public Patient(Guid personId)
    {
        PersonId = NotEmpty(personId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, int? weight = null, int? length = null, int? skull = null,
        string? blood = null, string? medicineSens = null, string? almSens = null, string? brothers = null,
        string? otherRelations = null, string? previousJob = null, int? smoke = null, int? drink = null,
        string? habits = null, int? security = null, string? kind = null, int? gender = null, Guid? pictureId = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Weight = weight ?? Weight;
        Length = length ?? Length;
        Skull = skull ?? Skull;
        Blood = Limit(blood, Blood, 100);
        MedicineSens = Limit(medicineSens, MedicineSens, 250);
        AlmSens = Limit(almSens, AlmSens, 250);
        Brothers = Limit(brothers, Brothers, 250);
        OtherRelations = Limit(otherRelations, OtherRelations, 100);
        PreviousJob = Limit(previousJob, PreviousJob, 100);
        Smoke = smoke ?? Smoke;
        Drink = drink ?? Drink;
        Habits = Limit(habits, Habits, 250);
        Security = security ?? Security;
        Kind = Limit(kind, Kind, 100);
        Gender = gender ?? Gender;
        PictureId = pictureId ?? PictureId;
    }
}
