namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>عادة لدى المريض. الجدول: hosPatientHabits000</summary>
public class PatientHabit : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid PatientId { get; private set; }  // PatientGUID
    public Guid HabitId { get; private set; }  // HabitGUID

    private PatientHabit() { }

    public PatientHabit(Guid patientId, Guid habitId)
    {
        PatientId = NotEmpty(patientId);
        HabitId = NotEmpty(habitId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null)
    {
        Number = number ?? Number;
    }
}
