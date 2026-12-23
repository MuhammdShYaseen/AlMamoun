namespace AlMamoun.Domain.Hospital.Surgery;

/// <summary>كلفة غرفة العمليات حسب المدة. الجدول: HosSurgeryTimeCost000</summary>
public class SurgeryTimeCost : AggregateRoot
{
    public decimal Period { get; private set; }
    public decimal Cost { get; private set; }
    public Guid TypeId { get; private set; }  // TypeGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? period = null, decimal? cost = null, Guid? typeId = null)
    {
        Period = period ?? Period;
        Cost = cost ?? Cost;
        TypeId = typeId ?? TypeId;
    }
}
